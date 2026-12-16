using TeamProject.Data;
using TeamProject.Services;

namespace TeamProject.Tests;

public class ProgressRuleTests
{
    [Theory]
    [InlineData(4, 5, ProgressStatus.Known)]
    [InlineData(3, 4, ProgressStatus.Repeat)]
    [InlineData(2, 2, ProgressStatus.Known)]
    [InlineData(0, 2, ProgressStatus.Repeat)]
    [InlineData(0, 0, ProgressStatus.Repeat)]
    public void StatusFor_KnownFromEightyPercent(int correct, int total, string expected) =>
        Assert.Equal(expected, ProgressRule.StatusFor(correct, total));

    [Theory]
    [InlineData(1, 3, 33)]
    [InlineData(2, 3, 67)]
    [InlineData(5, 0, 0)]
    public void Percent_RoundsAndSurvivesZeroTotal(int part, int whole, int expected) =>
        Assert.Equal(expected, ProgressRule.Percent(part, whole));
}
