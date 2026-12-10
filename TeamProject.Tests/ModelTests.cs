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
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only")
            .Options;
        using var db = new AppDbContext(options);

        Assert.Equal(expectedTable, db.Model.FindEntityType(entity)!.GetTableName());
    }
}
