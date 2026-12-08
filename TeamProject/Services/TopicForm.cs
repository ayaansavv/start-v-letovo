using System.ComponentModel.DataAnnotations;
using TeamProject.Data;

namespace TeamProject.Services;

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

public record TopicRow(int Id, string Subject, short Grade, short Semester, short SortOrder, string Title, int QuestionCount);
