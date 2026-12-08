using System.ComponentModel.DataAnnotations;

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

public record QuestionRow(int Id, string TopicTitle, string Subject, short Grade, short SortOrder, string QuestionText, string CorrectAnswer);

public record TopicOption(int Id, string Subject, short Grade, string Title);
