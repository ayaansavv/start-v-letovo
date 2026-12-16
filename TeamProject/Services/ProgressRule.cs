using TeamProject.Data;

namespace TeamProject.Services;

public static class ProgressRule
{
    public static bool IsKnown(int correct, int total) =>
        total > 0 && correct * 100 >= total * ProgressStatus.KnownPercent;

    public static string StatusFor(int correct, int total) =>
        IsKnown(correct, total) ? ProgressStatus.Known : ProgressStatus.Repeat;

    public static int Percent(int part, int whole) =>
        whole <= 0 ? 0 : (int)Math.Round(part * 100.0 / whole);
}
