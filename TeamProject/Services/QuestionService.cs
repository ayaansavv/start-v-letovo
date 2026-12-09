using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

// Форма вопроса: что куратор вводит руками. Порядковый номер вопроса считает сервис.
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

// CRUD вопросов — второй сущности, по тому же шаблону, что и темы.
public class QuestionService(IDbContextFactory<AppDbContext> dbFactory)
{
    // R — все вопросы вместе с их темой.
    public async Task<List<Question>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Questions
            .AsNoTracking()
            .Include(q => q.Topic)
            .OrderBy(q => q.Topic.Subject)
            .ThenBy(q => q.Topic.Grade)
            .ThenBy(q => q.Topic.Semester)
            .ThenBy(q => q.Topic.SortOrder)
            .ThenBy(q => q.SortOrder)
            .ToListAsync();
    }

    // Темы для выпадающего списка в форме вопроса.
    public async Task<List<Topic>> GetTopicsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Topics
            .AsNoTracking()
            .OrderBy(t => t.Subject)
            .ThenBy(t => t.Grade)
            .ThenBy(t => t.Semester)
            .ThenBy(t => t.SortOrder)
            .ToListAsync();
    }

    // R — один вопрос в виде формы, для страницы изменения.
    public async Task<QuestionForm?> GetFormAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var q = await db.Questions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (q is null) return null;
        return new QuestionForm { TopicId = q.TopicId, QuestionText = q.QuestionText, CorrectAnswer = q.CorrectAnswer };
    }

    // C и U — создать (id == null) или изменить вопрос. null — сохранено, иначе текст ошибки.
    public async Task<string?> SaveAsync(int? id, QuestionForm form)
    {
        // Бизнес-правило проекта: ответ — одно число или одно слово (AnswerRule.cs).
        var answerError = AnswerRule.Check(form.CorrectAnswer);
        if (answerError is not null) return answerError;

        await using var db = await dbFactory.CreateDbContextAsync();
        var topicId = form.TopicId!.Value;
        if (!await db.Topics.AnyAsync(t => t.Id == topicId))
            return "Тема не найдена";

        Question? question;
        if (id is null)
        {
            question = new Question();
            db.Questions.Add(question);
        }
        else
        {
            question = await db.Questions.FindAsync(id.Value);
            if (question is null) return "Вопрос не найден";
        }

        // Новый вопрос (или перенесённый в другую тему) встаёт в конец своей темы.
        if (id is null || question.TopicId != topicId)
        {
            var last = await db.Questions.Where(q => q.TopicId == topicId).MaxAsync(q => (short?)q.SortOrder) ?? 0;
            question.SortOrder = (short)(last + 1);
        }

        question.TopicId = topicId;
        question.QuestionText = form.QuestionText.Trim();
        question.CorrectAnswer = AnswerRule.Normalize(form.CorrectAnswer);
        await db.SaveChangesAsync();
        return null;
    }

    // D — удалить вопрос.
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Questions.Where(q => q.Id == id).ExecuteDeleteAsync();
        return null;
    }
}
