using TeamProject.Data;
using TeamProject.Services;

namespace TeamProject.Tests;

public class SelfTestTests
{
    [Theory]
    [InlineData("12", true)]
    [InlineData("-3", true)]
    [InlineData("0,5", true)]
    [InlineData("−4", true)]
    [InlineData("алым", false)]
    [InlineData("2F", false)]
    [InlineData("1 000", false)]
    public void IsNumber_RecognizesNumbers(string answer, bool expected) =>
        Assert.Equal(expected, AnswerRule.IsNumber(answer));

    [Fact]
    public void InputError_NumberExpected_RejectsLetters() =>
        Assert.Contains("число", AnswerRule.InputError("пять", expectNumber: true));

    [Theory]
    [InlineData("", true)]
    [InlineData("0,5", true)]
    [InlineData("наследование", false)]
    public void InputError_AcceptsEmptyAndRightType(string answer, bool expectNumber) =>
        Assert.Null(AnswerRule.InputError(answer, expectNumber));

    [Fact]
    public void InputError_WordExpected_RejectsSpaces() =>
        Assert.Contains("без пробелов", AnswerRule.InputError("два слова", expectNumber: false));

    [Fact]
    public void InputError_TooLong() =>
        Assert.NotNull(AnswerRule.InputError(new string('a', AnswerRule.MaxLength + 1), expectNumber: false));

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    [InlineData(5, 2)]
    [InlineData(6, 3)]
    public void Difficulty_ThreeEasyTwoMediumOneHard(int position, int level) =>
        Assert.Equal(level, Difficulty.Level(position));

    [Fact]
    public void Difficulty_Titles()
    {
        Assert.Equal("лёгкий", Difficulty.Title(1));
        Assert.Equal("средний", Difficulty.Title(2));
        Assert.Equal("сложный", Difficulty.Title(3));
    }

    [Fact]
    public void Catalog_EveryTopicHasSixCheckableQuestions()
    {
        Assert.All(TopicCatalog.Topics, t =>
        {
            Assert.Equal(TopicCatalog.QuestionsPerTopic, t.Questions.Length);
            Assert.All(t.Questions, q => Assert.Null(AnswerRule.Check(q.Answer)));
        });
    }

    [Fact]
    public void Catalog_CoversEverySubjectAndValidGrades()
    {
        Assert.Equal(Subjects.All.Order(), TopicCatalog.Topics.Select(t => t.Subject).Distinct().Order());
        Assert.All(TopicCatalog.Topics, t => Assert.InRange(t.Grade, 7, 10));
        Assert.All(TopicCatalog.Topics, t => Assert.InRange(t.Semester, 1, 2));
    }

    [Fact]
    public void Catalog_QuestionsDoNotRepeat()
    {
        var texts = TopicCatalog.Topics.SelectMany(t => t.Questions).Select(q => q.Text).ToList();

        Assert.Equal(texts.Count, texts.Distinct().Count());
    }

    [Fact]
    public void Catalog_TitlesAreUniqueInsideSubject()
    {
        var keys = TopicCatalog.Topics.Select(t => (t.Subject, t.Title)).ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Fact]
    public void MapFilter_ClassesAreSortedAndDistinct()
    {
        var topics = new[] { Topic(1, 8), Topic(2, 7), Topic(3, 8) };

        Assert.Equal(new short[] { 7, 8 }, MapFilter.Classes(topics));
    }

    [Theory]
    [InlineData(7, 7)]
    [InlineData(8, 8)]
    [InlineData(null, 8)]
    [InlineData(10, 8)]
    public void MapFilter_PickClass_UsesWantedOrLatest(int? wanted, int expected) =>
        Assert.Equal((short)expected, MapFilter.PickClass([7, 8], wanted));

    [Fact]
    public void MapFilter_PickClass_NoClasses() =>
        Assert.Null(MapFilter.PickClass([], 8));

    [Fact]
    public void StudyLinks_CatalogTopic_HasArticleBookAndCourses()
    {
        var links = StudyLinks.For(Subjects.Informatics, "Бинарный поиск", null);

        Assert.Contains(links, l => l.Kind == "Статья" && l.Url!.StartsWith("https://ru.wikipedia.org/"));
        Assert.Contains(links, l => l.Kind == "Книга");
        Assert.Contains(links, l => l.Url == "https://silvertests.ru");
    }

    [Fact]
    public void StudyLinks_CuratorLinkGoesFirst()
    {
        var links = StudyLinks.For(Subjects.Math, "Новая тема куратора", "https://example.org/topic");

        Assert.Equal("https://example.org/topic", links[0].Url);
        Assert.Contains(links, l => l.Url == "https://foxford.ru");
        Assert.DoesNotContain(links, l => l.Kind == "Книга");
    }

    private static MapTopic Topic(int id, short grade) =>
        new(id, Subjects.Math, grade, 1, $"Тема {id}", null, null, 6, ProgressStatus.NotChecked);
}
