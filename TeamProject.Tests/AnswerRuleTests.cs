using TeamProject.Services;

namespace TeamProject.Tests;

public class AnswerRuleTests
{
    [Theory]
    [InlineData("0,5", "0.5")]
    [InlineData("  Пифагор ", "пифагор")]
    [InlineData("ABC", "abc")]
    public void IsCorrect_IgnoresCaseSpacesAndDecimalComma(string given, string correct) =>
        Assert.True(AnswerRule.IsCorrect(given, correct));

    [Fact]
    public void IsCorrect_SkippedAnswer_IsWrong() =>
        Assert.False(AnswerRule.IsCorrect(null, "5"));

    [Theory]
    [InlineData("0.50", "0,5")]
    [InlineData("5.0", "5")]
    [InlineData("−1", "-1")]
    public void IsCorrect_ComparesNumbersByValue(string given, string correct) =>
        Assert.True(AnswerRule.IsCorrect(given, correct));

    [Fact]
    public void IsCorrect_WrongNumber_IsWrong() =>
        Assert.False(AnswerRule.IsCorrect("0,51", "0,5"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Check_RejectsEmptyAnswer(string answer) =>
        Assert.Equal("Укажите правильный ответ", AnswerRule.Check(answer));

    [Fact]
    public void Check_RejectsPhraseWithSpaces() =>
        Assert.Contains("без пробелов", AnswerRule.Check("x = 5"));

    [Fact]
    public void Check_LengthBoundary()
    {
        Assert.Null(AnswerRule.Check(new string('a', AnswerRule.MaxLength)));
        Assert.NotNull(AnswerRule.Check(new string('a', AnswerRule.MaxLength + 1)));
    }
}
