using TeamProject.Data;
using TeamProject.Services;

namespace TeamProject.Tests;

public class SiteContentTests
{
    [Fact]
    public void SchoolLinks_AreHttpsAndUnique()
    {
        var urls = SchoolLinks.Social.Concat(SchoolLinks.Sites).Select(l => l.Url).ToList();

        Assert.All(urls, u => Assert.StartsWith("https://", u));
        Assert.Equal(urls.Count, urls.Distinct().Count());
    }

    [Fact]
    public void Memo_HasLifeHelpAndSummerSections() =>
        Assert.Equal(new[] { "life", "help", "summer" }, Memo.Sections.Select(s => s.Id).ToArray());

    [Fact]
    public void Memo_HasNoSurveyNumbers()
    {
        var texts = Memo.Sections.SelectMany(s => s.Tips.Select(t => t.Text).Append(s.Lead));

        Assert.All(texts, t => Assert.DoesNotContain("из 25", t));
    }

    [Fact]
    public void SubjectView_EverySubjectHasItsOwnTheme() =>
        Assert.Equal(Subjects.All.Length, Subjects.All.Select(SubjectView.Css).Distinct().Count());
}
