using TeamProject.Services;

namespace TeamProject.Tests;

public class AccessRuleTests
{
    [Fact]
    public void Author_CanEditOwnTopic() =>
        Assert.True(AccessRule.CanEditTopic("u1", "u1", isAdmin: false));

    [Fact]
    public void Curator_CannotEditSomeoneElsesTopic() =>
        Assert.False(AccessRule.CanEditTopic("u1", "u2", isAdmin: false));

    [Fact]
    public void TopicWithoutAuthor_OnlyAdminCanEdit()
    {
        Assert.False(AccessRule.CanEditTopic(null, "u1", isAdmin: false));
        Assert.True(AccessRule.CanEditTopic(null, "admin", isAdmin: true));
    }

    [Fact]
    public void EmptyUserId_NeverMatchesAnything() =>
        Assert.False(AccessRule.CanEditTopic("", "", isAdmin: false));
}
