using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

public record SubjectSummary(string Subject, int Total, int Checked, int Known)
{
    public int Repeat => Checked - Known;
    public int NotChecked => Total - Checked;
}

public record MapTopic(
    int Id, string Subject, short Grade, short Semester, string Title, string? Summary,
    string? ReadMoreUrl, int QuestionCount, string Status);

public record TestQuestion(int Id, string Text, bool IsNumber, int Level);

public record SelfTest(
    int TopicId, string Title, string Subject, short Grade, string? ReadMoreUrl, List<TestQuestion> Questions);

public record TestResult(int Correct, int Total, string Status, HashSet<int> CorrectIds, bool Saved);

public class NewcomerService(IDbContextFactory<AppDbContext> dbFactory, ILogger<NewcomerService> logger)
{
    public async Task<Student?> GetStudentAsync(string userId)
    {
        if (userId.Length == 0)
            return null;

        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<Student?> GetDemoStudentAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Nickname == DbSeeder.DemoNickname);
    }

    public async Task<List<SubjectSummary>> GetSubjectsAsync(int grade, int? studentId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var rows =
            from t in db.Topics
            where t.Grade < grade
            join p in db.TopicProgress.Where(p => p.StudentId == studentId) on t.Id equals p.TopicId into results
            from p in results.DefaultIfEmpty()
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

    public async Task<List<MapTopic>> GetMapAsync(int grade, int? studentId, string subject)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await (
            from t in db.Topics
            where t.Subject == subject && t.Grade < grade
            join p in db.TopicProgress.Where(p => p.StudentId == studentId) on t.Id equals p.TopicId into results
            from p in results.DefaultIfEmpty()
            orderby t.Grade, t.Semester, t.SortOrder
            select new MapTopic(
                t.Id, t.Subject, t.Grade, t.Semester, t.Title, t.Summary, t.ReadMoreUrl, t.Questions.Count,
                p == null ? ProgressStatus.NotChecked
                    : p.CorrectCount * 100 >= p.TotalCount * ProgressStatus.KnownPercent ? ProgressStatus.Known
                    : ProgressStatus.Repeat)
        ).ToListAsync();
    }

    public async Task<List<MapTopic>> GetRepeatListAsync(int grade, int studentId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await (
            from p in db.TopicProgress
            where p.StudentId == studentId
                  && p.Topic.Grade < grade
                  && p.CorrectCount * 100 < p.TotalCount * ProgressStatus.KnownPercent
            orderby p.Topic.Subject, p.Topic.Grade, p.Topic.Semester, p.Topic.SortOrder
            select new MapTopic(
                p.Topic.Id, p.Topic.Subject, p.Topic.Grade, p.Topic.Semester, p.Topic.Title, p.Topic.Summary,
                p.Topic.ReadMoreUrl, p.Topic.Questions.Count, ProgressStatus.Repeat)
        ).ToListAsync();
    }

    public async Task<SelfTest?> GetTestAsync(int topicId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var topic = await db.Topics.AsNoTracking().FirstOrDefaultAsync(t => t.Id == topicId);
        if (topic is null)
            return null;

        var rows = await db.Questions
            .Where(q => q.TopicId == topicId)
            .OrderBy(q => q.SortOrder)
            .Select(q => new { q.Id, q.QuestionText, q.CorrectAnswer })
            .ToListAsync();
        var questions = rows
            .Select((q, i) => new TestQuestion(
                q.Id, q.QuestionText, AnswerRule.IsNumber(q.CorrectAnswer), Difficulty.Level(i + 1)))
            .ToList();
        return new SelfTest(topic.Id, topic.Title, topic.Subject, topic.Grade, topic.ReadMoreUrl, questions);
    }

    public async Task<TestResult> CheckAsync(int topicId, IReadOnlyDictionary<int, string> answers, string userId)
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
        var result = new TestResult(
            correctIds.Count, keys.Count, ProgressRule.StatusFor(correctIds.Count, keys.Count), correctIds, Saved: false);

        var student = userId.Length == 0 ? null : await db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student is null || keys.Count == 0)
            return result;

        var progress = await db.TopicProgress.FirstOrDefaultAsync(p => p.StudentId == student.Id && p.TopicId == topicId);
        if (progress is null)
        {
            progress = new TopicProgress { StudentId = student.Id, TopicId = topicId };
            db.TopicProgress.Add(progress);
        }
        progress.CorrectCount = (short)result.Correct;
        progress.TotalCount = (short)result.Total;
        progress.CheckedAt = DateTime.UtcNow;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (TopicService.IsUniqueViolation(ex))
        {
            return result with { Saved = true };
        }

        logger.LogInformation("Ученик {StudentId} прошёл самотест по теме {TopicId}: {Correct} из {Total}",
            student.Id, topicId, result.Correct, result.Total);
        return result with { Saved = true };
    }
}

public static class MapFilter
{
    public static List<short> Classes(IEnumerable<MapTopic> topics) =>
        topics.Select(t => t.Grade).Distinct().Order().ToList();

    public static short? PickClass(List<short> classes, int? wanted) =>
        classes.Count == 0 ? null
        : wanted is not null && classes.Contains((short)wanted.Value) ? (short)wanted.Value
        : classes[^1];

    public static List<MapTopic> Apply(IEnumerable<MapTopic> topics, string? query, string? status) =>
        topics
            .Where(t => string.IsNullOrEmpty(status) || t.Status == status)
            .Where(t => SearchText.Matches($"{t.Title} {t.Summary}", query))
            .ToList();
}
