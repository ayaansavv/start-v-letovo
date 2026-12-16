using TeamProject.Data;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Tests;

public class ModelTests
{
    [Fact]
    public void TableNames_AreSnakeCase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new AppDbContext(options);

        Assert.Equal("asp_net_users", db.Model.FindEntityType(typeof(ApplicationUser))!.GetTableName());
    }

    [Theory]
    [InlineData(typeof(Student), "students")]
    [InlineData(typeof(Topic), "topics")]
    [InlineData(typeof(Question), "questions")]
    [InlineData(typeof(TopicProgress), "topic_progress")]
    public void ProjectTables_MatchSchemaSql(Type entity, string expectedTable)
    {
        using var db = ModelOnly();

        Assert.Equal(expectedTable, db.Model.FindEntityType(entity)!.GetTableName());
    }

    [Fact]
    public void Student_OneProfilePerAccount()
    {
        using var db = ModelOnly();
        var index = db.Model.FindEntityType(typeof(Student))!.GetIndexes()
            .Single(i => i.Properties.Count == 1 && i.Properties[0].Name == nameof(Student.UserId));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Topic_VersionIsConcurrencyToken()
    {
        using var db = ModelOnly();
        var version = db.Model.FindEntityType(typeof(Topic))!.FindProperty(nameof(Topic.Version))!;

        Assert.True(version.IsConcurrencyToken);
    }

    [Fact]
    public void Topic_OwnerDeletion_KeepsTopic()
    {
        using var db = ModelOnly();
        var owner = db.Model.FindEntityType(typeof(Topic))!.GetForeignKeys()
            .Single(fk => fk.Properties[0].Name == nameof(Topic.OwnerUserId));

        Assert.Equal(DeleteBehavior.SetNull, owner.DeleteBehavior);
    }

    private static AppDbContext ModelOnly() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only")
            .Options);
}
