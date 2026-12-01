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
}
