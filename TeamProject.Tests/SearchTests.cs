using TeamProject.Data;
using TeamProject.Services;

namespace TeamProject.Tests;

public class SearchTests
{
    [Fact]
    public void Matches_IgnoresCaseAndLetterYo() =>
        Assert.True(SearchText.Matches("Четырёхугольники", "ЧЕТЫРЕХ"));

    [Fact]
    public void Matches_RequiresEveryWord()
    {
        Assert.True(SearchText.Matches("Квадратные уравнения", "квадр урав"));
        Assert.False(SearchText.Matches("Квадратные уравнения", "квадр корни"));
    }

    [Fact]
    public void Matches_EmptyQuery_KeepsEverything() =>
        Assert.True(SearchText.Matches("Любая тема", "   "));

    [Fact]
    public void MapFilter_CombinesStatusAndText()
    {
        var topics = new List<MapTopic>
        {
            Topic(1, "Квадратные корни", ProgressStatus.Known),
            Topic(2, "Квадратные уравнения", ProgressStatus.Repeat),
            Topic(3, "Линейные неравенства", ProgressStatus.Repeat),
        };

        var found = MapFilter.Apply(topics, "квадратные", ProgressStatus.Repeat);

        Assert.Equal(new[] { 2 }, found.Select(t => t.Id).ToArray());
    }

    [Fact]
    public void MemoSearch_FindsTipsByWord()
    {
        var found = Memo.Search("пансион");

        Assert.NotEmpty(found);
        Assert.All(found, s => Assert.NotEmpty(s.Tips));
    }

    [Fact]
    public void MemoSearch_UnknownWord_FindsNothing() =>
        Assert.Empty(Memo.Search("квазар"));

    [Fact]
    public void MemoSearch_EmptyQuery_ReturnsWholeMemo() =>
        Assert.Equal(Memo.Sections.Count, Memo.Search(null).Count);

    private static MapTopic Topic(int id, string title, string status) =>
        new(id, Subjects.Math, 8, 1, title, null, null, 1, status);
}
