using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

// Экраны новичка: главная, карта тем и самотест.
// Методы GetSubjectsAsync, GetMapAsync и GetTestAsync — это три запроса из db/queries.sql на LINQ.
// Пока вход не связан с учеником (урок 6), экраны показывают демо-ученика.
public class NewcomerService(IDbContextFactory<AppDbContext> dbFactory)
{
    public const string DemoNickname = "newbie_9a";

    // Кто смотрит экраны. Сейчас демо-ученик, на уроке 6 — тот, кто вошёл.
    public async Task<Student?> GetStudentAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Nickname == DemoNickname);
    }

    // Запрос 1, главная: по каждому предмету сколько тем уже прошли одноклассники,
    // сколько из них ученик проверил самотестом и сколько знает.
    public async Task<List<SubjectSummary>> GetSubjectsAsync(Student student)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var rows =
            from t in db.Topics
            where t.Grade < student.Grade                         // темы младших классов
            join p in db.TopicProgress.Where(p => p.StudentId == student.Id)
                on t.Id equals p.TopicId into results
            from p in results.DefaultIfEmpty()                    // LEFT JOIN: тема остаётся и без результата
            select new
            {
                t.Subject,
                Checked = p != null,
                Known = p != null && p.CorrectCount * 100 >= p.TotalCount * ProgressStatus.KnownPercent,
            };

        return await rows
            .GroupBy(x => x.Subject)
            .OrderBy(g => g.Key)
            .Select(g => new SubjectSummary(g.Key, g.Count(), g.Count(x => x.Checked), g.Count(x => x.Known)))
            .ToListAsync();
    }

    // Запрос 2, карта тем: темы предмета со статусом «знаю / надо повторить / не проверено».
    public async Task<List<MapTopic>> GetMapAsync(Student student, string subject)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await (
            from t in db.Topics
            where t.Subject == subject && t.Grade < student.Grade
            join p in db.TopicProgress.Where(p => p.StudentId == student.Id)
                on t.Id equals p.TopicId into results
            from p in results.DefaultIfEmpty()
            orderby t.Grade, t.Semester, t.SortOrder
            select new MapTopic(
                t.Id, t.Grade, t.Semester, t.Title, t.Summary, t.ReadMoreUrl,
                p == null ? ProgressStatus.NotChecked
                    : p.CorrectCount * 100 >= p.TotalCount * ProgressStatus.KnownPercent ? ProgressStatus.Known
                    : ProgressStatus.Repeat)
        ).ToListAsync();
    }

    // Запрос 3, самотест: вопросы темы БЕЗ правильных ответов — в браузер они не попадают.
    public async Task<SelfTest?> GetTestAsync(int topicId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var topic = await db.Topics.AsNoTracking().FirstOrDefaultAsync(t => t.Id == topicId);
        if (topic is null) return null;

        var questions = await db.Questions
            .Where(q => q.TopicId == topicId)
            .OrderBy(q => q.SortOrder)
            .Select(q => new TestQuestion(q.Id, q.QuestionText))
            .ToListAsync();
        return new SelfTest(topic.Id, topic.Title, topic.Subject, topic.Grade, questions);
    }

    // Проверка самотеста на сервере: правильные ответы читаем из базы только здесь.
    public async Task<TestResult> CheckAsync(int topicId, IReadOnlyDictionary<int, string> answers)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var keys = await db.Questions
            .Where(q => q.TopicId == topicId)
            .Select(q => new { q.Id, q.CorrectAnswer })
            .ToListAsync();

        var correctIds = keys
            .Where(k => answers.TryGetValue(k.Id, out var given) && AnswerRule.IsCorrect(given, k.CorrectAnswer))
            .Select(k => k.Id)
            .ToHashSet();
        return new TestResult(correctIds.Count, keys.Count, StatusFor(correctIds.Count, keys.Count), correctIds);
    }

    // «знаю» — от 80 % верных. Умножаем, а не делим: в целых числах 4 / 5 = 0.
    public static string StatusFor(int correct, int total) =>
        total > 0 && correct * 100 >= total * ProgressStatus.KnownPercent ? ProgressStatus.Known : ProgressStatus.Repeat;
}

// Что получают экраны новичка: только нужные им поля.
public record SubjectSummary(string Subject, int Total, int Checked, int Known);

public record MapTopic(int Id, short Grade, short Semester, string Title, string? Summary, string? ReadMoreUrl, string Status);

public record TestQuestion(int Id, string Text);

public record SelfTest(int TopicId, string Title, string Subject, short Grade, List<TestQuestion> Questions);

public record TestResult(int Correct, int Total, string Status, HashSet<int> CorrectIds);
