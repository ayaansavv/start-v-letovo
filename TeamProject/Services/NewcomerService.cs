using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

public record StudentInfo(int Id, string Nickname, short Grade);

public record SubjectSummary(string Subject, int Total, int Checked, int Known);

public record MapTopic(int Id, short Grade, short Semester, string Title, string? Summary, string? ReadMoreUrl, string Status);

public record TestQuestion(int Id, short SortOrder, string Text);

public record SelfTest(int TopicId, string Title, string Subject, short Grade, List<TestQuestion> Questions);

public record TestResult(int Correct, int Total, string Status, HashSet<int> CorrectIds);

public class NewcomerService(IDbContextFactory<AppDbContext> dbFactory)
{
    public const string DemoNickname = "newbie_9a";

    public async Task<StudentInfo?> GetDemoStudentAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Students
            .Where(s => s.Nickname == DemoNickname)
            .Select(s => new StudentInfo(s.Id, s.Nickname, s.Grade))
            .FirstOrDefaultAsync();
    }

    public async Task<List<SubjectSummary>> GetSubjectsAsync(StudentInfo student)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var rows =
            from t in db.Topics
            where t.Grade < student.Grade
            join p in db.TopicProgress.Where(p => p.StudentId == student.Id)
                on t.Id equals p.TopicId into results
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

    public async Task<List<MapTopic>> GetMapAsync(StudentInfo student, string subject)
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
                t.Id,
                t.Grade,
                t.Semester,
                t.Title,
                t.Summary,
                t.ReadMoreUrl,
                p == null ? ProgressStatus.NotChecked
                    : p.CorrectCount * 100 >= p.TotalCount * ProgressStatus.KnownPercent ? ProgressStatus.Known
                    : ProgressStatus.Repeat)
        ).ToListAsync();
    }

    public async Task<SelfTest?> GetTestAsync(int topicId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var topic = await db.Topics
            .Where(t => t.Id == topicId)
            .Select(t => new { t.Id, t.Title, t.Subject, t.Grade })
            .FirstOrDefaultAsync();
        if (topic is null) return null;

        var questions = await db.Questions
            .Where(q => q.TopicId == topicId)
            .OrderBy(q => q.SortOrder)
            .Select(q => new TestQuestion(q.Id, q.SortOrder, q.QuestionText))
            .ToListAsync();
        return new SelfTest(topic.Id, topic.Title, topic.Subject, topic.Grade, questions);
    }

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

    public static string StatusFor(int correct, int total) =>
        total > 0 && correct * 100 >= total * ProgressStatus.KnownPercent ? ProgressStatus.Known : ProgressStatus.Repeat;
}
