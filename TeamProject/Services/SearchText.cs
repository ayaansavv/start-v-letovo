namespace TeamProject.Services;

public static class SearchText
{
    public static string[] Words(string? query) =>
        string.IsNullOrWhiteSpace(query)
            ? []
            : query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(Normalize)
                .Where(w => w.Length > 0)
                .ToArray();

    public static bool Matches(string? text, string? query)
    {
        var words = Words(query);
        if (words.Length == 0)
            return true;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = Normalize(text);
        return words.All(w => normalized.Contains(w));
    }

    public static string Normalize(string text) =>
        text.Trim().ToLowerInvariant().Replace('ё', 'е');
}
