using System.ComponentModel.DataAnnotations;

namespace TeamProject.Data;

public static class Subjects
{
    public const string Math = "Математика";
    public const string Geometry = "Геометрия";
    public const string Informatics = "Информатика";

    public static readonly string[] All = [Math, Geometry, Informatics];
}

public static class ProgressStatus
{
    public const string NotChecked = "не проверено";
    public const string Known = "знаю";
    public const string Repeat = "надо повторить";

    public const int KnownPercent = 80;
}

public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Nickname { get; set; } = "";

    [Range(7, 11)]
    public short Grade { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public List<TopicProgress> Progress { get; set; } = [];
}

public class Topic
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Subject { get; set; } = Subjects.Math;

    [Range(7, 11)]
    public short Grade { get; set; }

    [Range(1, 2)]
    public short Semester { get; set; } = 1;

    [Required, MaxLength(150)]
    public string Title { get; set; } = "";

    public string? Summary { get; set; }

    [MaxLength(300)]
    public string? ReadMoreUrl { get; set; }

    [Range(1, short.MaxValue)]
    public short SortOrder { get; set; } = 1;

    public string? OwnerUserId { get; set; }
    public ApplicationUser? Owner { get; set; }

    [Timestamp]
    public uint Version { get; set; }

    public List<Question> Questions { get; set; } = [];
    public List<TopicProgress> Progress { get; set; } = [];
}

public class Question
{
    public int Id { get; set; }

    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;

    [Required]
    public string QuestionText { get; set; } = "";

    [Required, MaxLength(50)]
    public string CorrectAnswer { get; set; } = "";

    [Range(1, short.MaxValue)]
    public short SortOrder { get; set; } = 1;
}

public class TopicProgress
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;

    public short CorrectCount { get; set; }
    public short TotalCount { get; set; }

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}
