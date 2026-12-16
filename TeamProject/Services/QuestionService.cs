using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

public class QuestionForm
{
    [Required(ErrorMessage = "Выберите тему")]
    public int? TopicId { get; set; }

    [Required(ErrorMessage = "Напишите текст вопроса")]
    [MaxLength(1000, ErrorMessage = "Не длиннее 1000 символов")]
    public string QuestionText { get; set; } = "";

    [Required(ErrorMessage = "Укажите правильный ответ")]
    [MaxLength(AnswerRule.MaxLength, ErrorMessage = "Не длиннее 50 символов")]
    public string CorrectAnswer { get; set; } = "";
}

public record QuestionRow(
    int Id, int TopicId, string TopicTitle, string Subject, short Grade,
    short SortOrder, string QuestionText, string CorrectAnswer, bool CanEdit);

public record TopicOption(int Id, string Subject, short Grade, string Title);

public class QuestionService(IDbContextFactory<AppDbContext> dbFactory, ILogger<QuestionService> logger)
{
    public const string NotAllowedMessage = "Вопросы темы может менять только её автор или администратор";

    public async Task<List<QuestionRow>> GetAllAsync(string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var rows = await db.Questions
            .OrderBy(q => q.Topic.Subject)
            .ThenBy(q => q.Topic.Grade)
            .ThenBy(q => q.Topic.Semester)
            .ThenBy(q => q.Topic.SortOrder)
            .ThenBy(q => q.SortOrder)
            .Select(q => new
            {
                q.Id, q.TopicId, q.Topic.Title, q.Topic.Subject, q.Topic.Grade, q.SortOrder,
                q.QuestionText, q.CorrectAnswer, q.Topic.OwnerUserId,
            })
            .ToListAsync();

        return rows
            .Select(r => new QuestionRow(
                r.Id, r.TopicId, r.Title, r.Subject, r.Grade, r.SortOrder, r.QuestionText, r.CorrectAnswer,
                AccessRule.CanEditTopic(r.OwnerUserId, userId, isAdmin)))
            .ToList();
    }

    public async Task<List<TopicOption>> GetEditableTopicsAsync(string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Topics
            .Where(t => isAdmin || t.OwnerUserId == userId)
            .OrderBy(t => t.Subject)
            .ThenBy(t => t.Grade)
            .ThenBy(t => t.Semester)
            .ThenBy(t => t.SortOrder)
            .Select(t => new TopicOption(t.Id, t.Subject, t.Grade, t.Title))
            .ToListAsync();
    }

    public async Task<(QuestionForm? Form, string? Error)> GetFormAsync(int id, string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var q = await db.Questions.AsNoTracking().Include(x => x.Topic).FirstOrDefaultAsync(x => x.Id == id);
        if (q is null)
            return (null, "Вопрос не найден");
        if (!AccessRule.CanEditTopic(q.Topic.OwnerUserId, userId, isAdmin))
            return (null, NotAllowedMessage);

        return (new QuestionForm { TopicId = q.TopicId, QuestionText = q.QuestionText, CorrectAnswer = q.CorrectAnswer }, null);
    }

    public async Task<string?> SaveAsync(int? id, QuestionForm form, string userId, bool isAdmin)
    {
        var answerError = AnswerRule.Check(form.CorrectAnswer);
        if (answerError is not null)
            return answerError;

        var text = form.QuestionText.Trim();
        if (text.Length == 0)
            return "Напишите текст вопроса";
        if (form.TopicId is null)
            return "Выберите тему";

        await using var db = await dbFactory.CreateDbContextAsync();
        var topicId = form.TopicId.Value;
        var topic = await db.Topics.FindAsync(topicId);
        if (topic is null)
            return "Тема не найдена";
        if (!AccessRule.CanEditTopic(topic.OwnerUserId, userId, isAdmin))
            return NotAllowedMessage;

        Question? question;
        if (id is null)
        {
            question = new Question();
            db.Questions.Add(question);
        }
        else
        {
            question = await db.Questions.Include(x => x.Topic).FirstOrDefaultAsync(x => x.Id == id.Value);
            if (question is null)
                return "Вопрос не найден";
            if (!AccessRule.CanEditTopic(question.Topic.OwnerUserId, userId, isAdmin))
                return NotAllowedMessage;
        }

        if (id is null || question.TopicId != topicId)
        {
            var last = await db.Questions.Where(q => q.TopicId == topicId).MaxAsync(q => (short?)q.SortOrder) ?? 0;
            question.SortOrder = (short)(last + 1);
        }

        question.TopicId = topicId;
        question.QuestionText = text;
        question.CorrectAnswer = AnswerRule.Normalize(form.CorrectAnswer);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (TopicService.IsUniqueViolation(ex))
        {
            return "Вопрос с таким номером только что добавил кто-то другой. Нажмите «Сохранить» ещё раз.";
        }

        logger.LogInformation("Сохранён вопрос {QuestionId} в теме {TopicId}", question.Id, topicId);
        return null;
    }

    public async Task<string?> DeleteAsync(int id, string userId, bool isAdmin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var deleted = await db.Questions
            .Where(q => q.Id == id && (isAdmin || q.Topic.OwnerUserId == userId))
            .ExecuteDeleteAsync();
        if (deleted == 0)
            return "Вопрос не найден или чужой";

        logger.LogInformation("Удалён вопрос {QuestionId}", id);
        return null;
    }
}
