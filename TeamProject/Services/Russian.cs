namespace TeamProject.Services;

public static class Russian
{
    public static string Plural(int n, string one, string few, string many)
    {
        var lastTwo = Math.Abs(n) % 100;
        var last = lastTwo % 10;
        if (lastTwo is >= 11 and <= 14) return many;
        if (last == 1) return one;
        if (last is >= 2 and <= 4) return few;
        return many;
    }
}
