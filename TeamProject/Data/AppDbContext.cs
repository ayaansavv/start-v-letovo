using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<TopicProgress> TopicProgress => Set<TopicProgress>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Student>(e =>
        {
            e.HasIndex(x => x.Nickname).IsUnique();
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.UserId).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("ck_students_grade", "grade BETWEEN 7 AND 11"));
        });

        b.Entity<Topic>(e =>
        {
            e.Property(x => x.Version).HasColumnName("xmin");
            e.HasIndex(x => new { x.Subject, x.Grade, x.Title }).IsUnique();
            e.HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_topics_subject", "subject IN ('Математика', 'Геометрия', 'Информатика')");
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
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.TopicId, x.SortOrder }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("ck_questions_sort_order", "sort_order > 0"));
        });

        b.Entity<TopicProgress>(e =>
        {
            e.HasOne(x => x.Student)
                .WithMany(s => s.Progress)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Topic)
                .WithMany(t => t.Progress)
                .HasForeignKey(x => x.TopicId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.StudentId, x.TopicId }).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_topic_progress_correct", "correct_count >= 0");
                t.HasCheckConstraint("ck_topic_progress_total", "total_count > 0");
                t.HasCheckConstraint("ck_topic_progress_correct_le_total", "correct_count <= total_count");
            });
        });

        UseSnakeCaseNames(b);
    }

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
