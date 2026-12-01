using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Data;

// IdentityDbContext уже содержит таблицы пользователей и ролей.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // TODO (урок 4): таблицы вашего проекта, например
    // public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b); // обязательно первой строкой: настраивает таблицы Identity

        // TODO (урок 4): уникальные индексы, CHECK-ограничения и связи, например
        // b.Entity<Book>().HasIndex(x => x.Title).IsUnique();

        UseSnakeCaseNames(b);
    }

    // В PostgreSQL принято писать имена в snake_case: books, author_id, asp_net_users.
    // Без этого EF создаст "Books" и "AuthorId", и в SQL их придётся брать в кавычки.
    private static void UseSnakeCaseNames(ModelBuilder b)
    {
        foreach (var entity in b.Model.GetEntityTypes())
        {
            var table = entity.GetTableName();
            if (table is not null) entity.SetTableName(ToSnake(table));

            foreach (var p in entity.GetProperties())
            {
                var column = p.GetColumnName();
                if (column is not null) p.SetColumnName(ToSnake(column));
            }

            foreach (var key in entity.GetKeys())
            {
                var name = key.GetName();
                if (name is not null) key.SetName(ToSnake(name));
            }

            foreach (var fk in entity.GetForeignKeys())
            {
                var name = fk.GetConstraintName();
                if (name is not null) fk.SetConstraintName(ToSnake(name));
            }

            foreach (var index in entity.GetIndexes())
            {
                var name = index.GetDatabaseName();
                if (name is not null) index.SetDatabaseName(ToSnake(name));
            }
        }
    }

    private static string ToSnake(string name) =>
        Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
}
