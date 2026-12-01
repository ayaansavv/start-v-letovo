using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Data;

// IdentityDbContext уже содержит таблицы пользователей и ролей.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Таблицы проекта. Имя свойства становится именем таблицы: TopicProgress → topic_progress.
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<TopicProgress> TopicProgress => Set<TopicProgress>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b); // обязательно первой строкой: настраивает таблицы Identity

        // Правила из db/schema.sql. Внутри CHECK пишем имена столбцов уже в snake_case,
        // потому что это кусок SQL, который попадёт в базу как есть.

        b.Entity<Student>(e =>
        {
            e.HasIndex(x => x.Nickname).IsUnique();                       // ник не повторяется
            e.ToTable(t => t.HasCheckConstraint("ck_students_grade", "grade BETWEEN 7 AND 11"));
        });

        b.Entity<Topic>(e =>
        {
            e.HasIndex(x => new { x.Subject, x.Grade, x.Title }).IsUnique(); // тема не дублируется в классе
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_topics_subject", "subject IN ('Математика', 'Геометрия')");
                t.HasCheckConstraint("ck_topics_grade", "grade BETWEEN 7 AND 11");
                t.HasCheckConstraint("ck_topics_semester", "semester IN (1, 2)");
                t.HasCheckConstraint("ck_topics_sort_order", "sort_order > 0");
            });
        });

        b.Entity<Question>(e =>
        {
            e.HasOne(x => x.Topic)
                .WithMany(t => t.Questions)
                .HasForeignKey(x => x.TopicId)
                .OnDelete(DeleteBehavior.Cascade);                         // удалили тему — удалились вопросы
            e.HasIndex(x => new { x.TopicId, x.SortOrder }).IsUnique();   // порядок вопросов не повторяется
            e.ToTable(t => t.HasCheckConstraint("ck_questions_sort_order", "sort_order > 0"));
        });

        b.Entity<TopicProgress>(e =>
        {
            e.HasOne(x => x.Student)
                .WithMany(s => s.Progress)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);                         // удалили ученика — удалились результаты
            e.HasOne(x => x.Topic)
                .WithMany(t => t.Progress)
                .HasForeignKey(x => x.TopicId)
                .OnDelete(DeleteBehavior.Cascade);                         // удалили тему — удалились результаты
            e.HasIndex(x => new { x.StudentId, x.TopicId }).IsUnique();   // по теме одна отметка
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_topic_progress_correct", "correct_count >= 0");
                t.HasCheckConstraint("ck_topic_progress_total", "total_count > 0");
                t.HasCheckConstraint("ck_topic_progress_correct_le_total", "correct_count <= total_count");
            });
        });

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
