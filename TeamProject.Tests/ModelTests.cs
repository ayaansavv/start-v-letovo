using TeamProject.Data;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Tests;

// Урок 7: добавьте рядом файл с тестами бизнес-правил вашего сервиса
// (образец — Arena.Tests/TournamentServiceTests.cs).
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

    // Имена таблиц проекта совпадают с db/schema.sql.
    // Модель строим с провайдером PostgreSQL (как в приложении): правило «имя таблицы = имя DbSet»
    // действует только для реляционных баз, InMemory его не знает. К базе тест не подключается —
    // строка подключения нужна только для построения модели.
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
