using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

public class TopicService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<List<TopicRow>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Topics
            .OrderBy(t => t.Subject)
            .ThenBy(t => t.Grade)
            .ThenBy(t => t.Semester)
            .ThenBy(t => t.SortOrder)
            .Select(t => new TopicRow(t.Id, t.Subject, t.Grade, t.Semester, t.SortOrder, t.Title, t.Questions.Count))
            .ToListAsync();
    }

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
