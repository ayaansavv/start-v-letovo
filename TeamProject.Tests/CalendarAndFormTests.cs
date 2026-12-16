using System.ComponentModel.DataAnnotations;
using TeamProject.Services;

namespace TeamProject.Tests;

public class CalendarAndFormTests
{
    [Theory]
    [InlineData(2026, 12, 16, 259)]
    [InlineData(2027, 8, 31, 1)]
    [InlineData(2027, 9, 1, 0)]
    [InlineData(2027, 9, 2, 365)]
    public void DaysUntilSchool_CountsToNextFirstOfSeptember(int year, int month, int day, int expected) =>
        Assert.Equal(expected, SchoolCalendar.DaysUntilSchool(new DateOnly(year, month, day)));

    [Theory]
    [InlineData(1, "день")]
    [InlineData(2, "дня")]
    [InlineData(5, "дней")]
    [InlineData(11, "дней")]
    [InlineData(21, "день")]
    [InlineData(112, "дней")]
    public void Plural_ChoosesRussianForm(int n, string expected) =>
        Assert.Equal(expected, Russian.Plural(n, "день", "дня", "дней"));

    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    [InlineData(11, true)]
    [InlineData(12, false)]
    public void TopicForm_GradeFromSevenToEleven(int grade, bool valid)
    {
        var form = new TopicForm { Title = "Теорема Пифагора", Grade = grade };
        Assert.Equal(valid, Validate(form).Count == 0);
    }

    [Fact]
    public void RegisterForm_PasswordsMustMatch()
    {
        var form = new RegisterModel
        {
            Nickname = "newbie",
            Email = "newbie@example.com",
            Password = "secret1",
            ConfirmPassword = "secret2",
        };

        Assert.Contains(Validate(form), r => r.ErrorMessage == "Пароли не совпадают");
    }

    [Fact]
    public void RegisterForm_NicknameTooShort()
    {
        var form = new RegisterModel
        {
            Nickname = "a",
            Email = "newbie@example.com",
            Password = "secret1",
            ConfirmPassword = "secret1",
        };

        Assert.Contains(Validate(form), r => r.MemberNames.Contains(nameof(RegisterModel.Nickname)));
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
