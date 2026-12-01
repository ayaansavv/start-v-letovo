using System.ComponentModel.DataAnnotations;

namespace TeamProject.Data;

// ============================================================
//  Сущности проекта «Старт в Летово» — по ER-диаграмме db/er-diagram.png.
//  Одна сущность = одна таблица. Имена в базе переводятся в snake_case
//  (см. AppDbContext.UseSnakeCaseNames): Topic → topics, ReadMoreUrl → read_more_url.
//  Правила (UNIQUE, CHECK, что будет при удалении) описаны в AppDbContext.OnModelCreating.
// ============================================================

// Предметы, для которых есть карта тем. В базе это проверяет CHECK-ограничение.
public static class Subjects
{
    public const string Math = "Математика";
    public const string Geometry = "Геометрия";
}

// Статус темы у ученика. В базе НЕ хранится — вычисляется в запросе
// из correct_count и total_count (вычисляемое не храним).
public static class ProgressStatus
{
    public const string NotChecked = "не проверено";
    public const string Known = "знаю";
    public const string Repeat = "надо повторить";

    public const int KnownPercent = 80;   // «знаю» — от 80 % верных ответов
}

// Ученик-новичок → таблица students
public class Student
{
    public int Id { get; set; }                                   // первичный ключ

    [Required, MaxLength(30)]
    public string Nickname { get; set; } = "";                    // ник вместо ФИО: меньше личных данных

    [Range(7, 11)]
    public short Grade { get; set; }                              // класс, в который поступил

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;    // время — только UTC

    public List<TopicProgress> Progress { get; set; } = [];       // результаты самотестов (навигация)
}

// Тема программы — главная сущность → таблица topics
public class Topic
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Subject { get; set; } = Subjects.Math;          // Математика или Геометрия

    [Range(7, 11)]
    public short Grade { get; set; }                              // в каком классе тему проходят

    [Range(1, 2)]
    public short Semester { get; set; } = 1;                      // полугодие

    [Required, MaxLength(150)]
    public string Title { get; set; } = "";

    public string? Summary { get; set; }                          // коротко: что нужно знать

    [MaxLength(300)]
    public string? ReadMoreUrl { get; set; }                      // кнопка «Что почитать?»

    [Range(1, short.MaxValue)]
    public short SortOrder { get; set; } = 1;                     // порядок внутри полугодия

    public List<Question> Questions { get; set; } = [];           // вопросы самотеста (1 : N)
    public List<TopicProgress> Progress { get; set; } = [];       // результаты учеников
}

// Вопрос самотеста → таблица questions. У темы много вопросов (1 : N).
public class Question
{
    public int Id { get; set; }

    public int TopicId { get; set; }                              // внешний ключ → topics.id
    public Topic Topic { get; set; } = null!;                     // навигационное свойство

    [Required]
    public string QuestionText { get; set; } = "";

    [Required, MaxLength(50)]
    public string CorrectAnswer { get; set; } = "";               // короткий ответ: число или слово

    [Range(1, short.MaxValue)]
    public short SortOrder { get; set; } = 1;
}

// Результат самотеста → таблица topic_progress.
// Таблица-связка «ученик ↔ тема» (M : N): одна строка = «ученик X, тема Y, решил A из B».
public class TopicProgress
{
    public int Id { get; set; }

    public int StudentId { get; set; }                            // внешний ключ → students.id
    public Student Student { get; set; } = null!;

    public int TopicId { get; set; }                              // внешний ключ → topics.id
    public Topic Topic { get; set; } = null!;

    public short CorrectCount { get; set; }                       // верных ответов
    public short TotalCount { get; set; }                         // всего вопросов в попытке

    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}
