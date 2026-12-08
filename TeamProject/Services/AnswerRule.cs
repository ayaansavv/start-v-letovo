namespace TeamProject.Services;

public static class AnswerRule
{
    public const int MaxLength = 50;

    public static string Normalize(string answer) =>
        answer.Trim().Replace(',', '.').ToLowerInvariant();

    public static string? Check(string answer)
    {
        var normalized = Normalize(answer);
        if (normalized.Length == 0)
            return "Укажите правильный ответ";
        if (normalized.Length > MaxLength)
            return $"Ответ — не длиннее {MaxLength} символов";
        if (normalized.Any(char.IsWhiteSpace))
            return "Ответ — одно число или одно слово без пробелов: так самотест сможет проверить его автоматически";
        return null;
    }
}
