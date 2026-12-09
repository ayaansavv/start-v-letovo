using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

// Форма темы: только то, что куратор вводит руками, и правило для каждого поля.
// Id и списка вопросов здесь нет, поэтому через форму их не подменить (защита от overposting).
public class TopicForm
{
    public static readonly string[] SubjectOptions = [Subjects.Math, Subjects.Geometry];

    [Required(ErrorMessage = "Выберите предмет")]
    public string Subject { get; set; } = Subjects.Math;

    [Range(7, 11, ErrorMessage = "Класс — от 7 до 11")]
    public int Grade { get; set; } = 8;

    [Range(1, 2, ErrorMessage = "Полугодие — 1 или 2")]
    public int Semester { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Порядок — от 1 до 100")]
    public int SortOrder { get; set; } = 1;

    [Required(ErrorMessage = "Укажите название")]
    [MaxLength(150, ErrorMessage = "Не длиннее 150 символов")]
    public string Title { get; set; } = "";

    [MaxLength(500, ErrorMessage = "Не длиннее 500 символов")]
    public string? Summary { get; set; }

    [MaxLength(300, ErrorMessage = "Не длиннее 300 символов")]
    public string? ReadMoreUrl { get; set; }
}

// CRUD тем — главной сущности. Страницы Topics и TopicEdit в базу не ходят, а вызывают эти методы.
public class TopicService(IDbContextFactory<AppDbContext> dbFactory)
{
    // R — список тем. Include подтягивает вопросы тем же запросом, чтобы показать их число.
    public async Task<List<Topic>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Topics
            .AsNoTracking()
            .Include(t => t.Questions)
            .OrderBy(t => t.Subject)
            .ThenBy(t => t.Grade)
            .ThenBy(t => t.Semester)
            .ThenBy(t => t.SortOrder)
            .ToListAsync();
    }

    // R — одна тема в виде формы, для страницы изменения.
    public async Task<TopicForm?> GetFormAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var t = await db.Topics.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return null;
        return new TopicForm
        {
            Subject = t.Subject,
            Grade = t.Grade,
            Semester = t.Semester,
            SortOrder = t.SortOrder,
            Title = t.Title,
            Summary = t.Summary,
            ReadMoreUrl = t.ReadMoreUrl,
        };
    }

    // C и U — создать (id == null) или изменить тему.
    // Возвращает null, если всё сохранено, или текст ошибки, который страница покажет красным.
    public async Task<string?> SaveAsync(int? id, TopicForm form)
    {
        if (!TopicForm.SubjectOptions.Contains(form.Subject))
            return "Такого предмета нет в карте тем";

        var url = string.IsNullOrWhiteSpace(form.ReadMoreUrl) ? null : form.ReadMoreUrl.Trim();
        if (url is not null && !IsWebLink(url))
            return "Ссылка «Что почитать?» должна начинаться с http:// или https://";

        await using var db = await dbFactory.CreateDbContextAsync();
        var title = form.Title.Trim();
        if (await db.Topics.AnyAsync(t => t.Subject == form.Subject && t.Grade == form.Grade && t.Title == title && t.Id != id))
            return "Такая тема в этом классе уже есть";

        Topic? topic;
        if (id is null)
        {
            topic = new Topic();
            db.Topics.Add(topic);
        }
        else
        {
            topic = await db.Topics.FindAsync(id.Value);
            if (topic is null) return "Тема не найдена";
        }

        topic.Subject = form.Subject;
        topic.Grade = (short)form.Grade;
        topic.Semester = (short)form.Semester;
        topic.SortOrder = (short)form.SortOrder;
        topic.Title = title;
        topic.Summary = string.IsNullOrWhiteSpace(form.Summary) ? null : form.Summary.Trim();
        topic.ReadMoreUrl = url;
        await db.SaveChangesAsync();
        return null;
    }

    // D — удалить тему. Её вопросы и результаты учеников удалит сама база (ON DELETE CASCADE).
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Topics.Where(t => t.Id == id).ExecuteDeleteAsync();
        return null;
    }

    private static bool IsWebLink(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
