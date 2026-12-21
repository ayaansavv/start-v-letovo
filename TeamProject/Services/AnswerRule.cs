using System.Globalization;

namespace TeamProject.Services;

public static class AnswerRule
{
    public const int MaxLength = 50;

    private const NumberStyles NumberStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public static string Normalize(string answer) =>
        answer.Trim().Replace(',', '.').Replace('−', '-').ToLowerInvariant();

    public static bool IsNumber(string answer) => TryNumber(Normalize(answer), out _);

    public static bool IsCorrect(string? given, string correct)
    {
        if (given is null)
            return false;

        var a = Normalize(given);
        var b = Normalize(correct);
        if (TryNumber(a, out var x) && TryNumber(b, out var y))
            return x == y;
        return a == b;
    }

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

    public static string? InputError(string given, bool expectNumber)
    {
        var value = Normalize(given);
        if (value.Length == 0)
            return null;
        if (value.Length > MaxLength)
            return $"Не длиннее {MaxLength} символов";
        if (expectNumber && !TryNumber(value, out _))
            return "Здесь нужно число, например 12, -3 или 0,5";
        if (!expectNumber && value.Any(char.IsWhiteSpace))
            return "Здесь нужно одно слово без пробелов";
        return null;
    }

    private static bool TryNumber(string normalized, out decimal value) =>
        decimal.TryParse(normalized, NumberStyle, CultureInfo.InvariantCulture, out value);
}
