using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TeamProject.Data;

namespace TeamProject.Services;

public class TopicForm
{
    public static readonly string[] SubjectOptions = Subjects.All;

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

    public uint Version { get; set; }
}

public record TopicRow(
    int Id, string Subject, short Grade, short Semester, short SortOrder, string Title,
    int QuestionCount, int CheckedCount, int KnownCount, string? OwnerEmail, bool CanEdit);

public class TopicService(IDbContextFactory<AppDbContext> dbFactory, ILogger<TopicService> logger)
{
    public const string NotAllowedMessage = "Эту тему может менять только её автор или администратор";

    public async Task<List<TopicRow>> GetAllAsync(string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var rows = await db.Topics
            .OrderBy(t => t.Subject)
            .ThenBy(t => t.Grade)
            .ThenBy(t => t.Semester)
            .ThenBy(t => t.SortOrder)
            .Select(t => new
            {
                t.Id, t.Subject, t.Grade, t.Semester, t.SortOrder, t.Title, t.OwnerUserId,
                OwnerEmail = t.Owner != null ? t.Owner.Email : null,
                QuestionCount = t.Questions.Count,
                CheckedCount = t.Progress.Count,
                KnownCount = t.Progress.Count(p => p.CorrectCount * 100 >= p.TotalCount * ProgressStatus.KnownPercent),
            })
            .ToListAsync();

        return rows
            .Select(r => new TopicRow(
                r.Id, r.Subject, r.Grade, r.Semester, r.SortOrder, r.Title,
                r.QuestionCount, r.CheckedCount, r.KnownCount, r.OwnerEmail,
                AccessRule.CanEditTopic(r.OwnerUserId, userId, isAdmin)))
            .ToList();
    }

    public async Task<(TopicForm? Form, string? Error)> GetFormAsync(int id, string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var t = await db.Topics.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null)
            return (null, "Тема не найдена");
        if (!AccessRule.CanEditTopic(t.OwnerUserId, userId, isAdmin))
            return (null, NotAllowedMessage);

        return (new TopicForm
        {
            Subject = t.Subject,
            Grade = t.Grade,
            Semester = t.Semester,
            SortOrder = t.SortOrder,
            Title = t.Title,
            Summary = t.Summary,
            ReadMoreUrl = t.ReadMoreUrl,
            Version = t.Version,
        }, null);
    }

    public async Task<string?> SaveAsync(int? id, TopicForm form, string userId, bool isAdmin)
    {
        if (!TopicForm.SubjectOptions.Contains(form.Subject))
            return "Такого предмета нет в карте тем";

        var title = form.Title.Trim();
        if (title.Length == 0)
            return "Укажите название";

        var url = string.IsNullOrWhiteSpace(form.ReadMoreUrl) ? null : form.ReadMoreUrl.Trim();
        if (url is not null && !IsWebLink(url))
            return "Ссылка «Что почитать?» должна начинаться с http:// или https://";

        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.Topics.AnyAsync(t => t.Subject == form.Subject && t.Grade == form.Grade && t.Title == title && t.Id != id))
            return "Такая тема в этом классе уже есть";

        Topic? topic;
        if (id is null)
        {
            topic = new Topic { OwnerUserId = userId };
            db.Topics.Add(topic);
        }
        else
        {
            topic = await db.Topics.FindAsync(id.Value);
            if (topic is null)
                return "Тема не найдена";
            if (!AccessRule.CanEditTopic(topic.OwnerUserId, userId, isAdmin))
                return NotAllowedMessage;
            db.Entry(topic).Property(t => t.Version).OriginalValue = form.Version;
        }

        topic.Subject = form.Subject;
        topic.Grade = (short)form.Grade;
        topic.Semester = (short)form.Semester;
        topic.SortOrder = (short)form.SortOrder;
        topic.Title = title;
        topic.Summary = string.IsNullOrWhiteSpace(form.Summary) ? null : form.Summary.Trim();
        topic.ReadMoreUrl = url;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return "Пока вы редактировали, тему уже изменил кто-то другой. Откройте её заново.";
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return "Такая тема в этом классе уже есть";
        }

        logger.LogInformation("Сохранена тема {TopicId} «{Title}»", topic.Id, topic.Title);
        return null;
    }

    public async Task<string?> DeleteAsync(int id, string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var deleted = await db.Topics
            .Where(t => t.Id == id && (isAdmin || t.OwnerUserId == userId))
            .ExecuteDeleteAsync();
        if (deleted == 0)
            return "Тема не найдена или чужая";

        logger.LogInformation("Удалена тема {TopicId}", id);
        return null;
    }

    internal static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    private static bool IsWebLink(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
