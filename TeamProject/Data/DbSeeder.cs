using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string CuratorRole = "Curator";
    public const string NewcomerRole = "Newcomer";
    public const string CatalogRoles = CuratorRole + "," + AdminRole;

    public const string DemoCuratorEmail = "curator@school.local";
    public const string DemoNewcomerEmail = "newbie@school.local";
    public const string DemoNickname = "newbie_9a";

    private const string OldUserRole = "User";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();

        if (!db.Database.GetMigrations().Any())
        {
            logger.LogError("В проекте нет ни одной миграции. Выполните: dotnet ef migrations add InitialCreate");
            return;
        }
        await db.Database.MigrateAsync();

        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { AdminRole, CuratorRole, NewcomerRole })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        await MoveOldUsersToNewcomersAsync(roles, users, logger);

        var adminEmail = config["Seed:AdminEmail"];
        var adminPassword = config["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            await EnsureUserAsync(users, adminEmail, adminPassword, AdminRole, logger);

        await SeedCatalogAsync(db, logger);
        await SeedStudentsAsync(db, logger);

        var demoPassword = config["Seed:DemoPassword"];
        if (!string.IsNullOrWhiteSpace(demoPassword))
            await SeedDemoAccountsAsync(db, users, demoPassword, logger);
    }

    private static async Task MoveOldUsersToNewcomersAsync(
        RoleManager<IdentityRole> roles, UserManager<ApplicationUser> users, ILogger logger)
    {
        var oldRole = await roles.FindByNameAsync(OldUserRole);
        if (oldRole is null)
            return;

        foreach (var user in await users.GetUsersInRoleAsync(OldUserRole))
        {
            await users.RemoveFromRoleAsync(user, OldUserRole);
            if (!await users.IsInRoleAsync(user, NewcomerRole))
                await users.AddToRoleAsync(user, NewcomerRole);
        }
        await roles.DeleteAsync(oldRole);
        logger.LogInformation("Роль {Old} заменена ролью {New}", OldUserRole, NewcomerRole);
    }

    private static async Task<(ApplicationUser? User, bool Created)> EnsureUserAsync(
        UserManager<ApplicationUser> users, string email, string password, string role, ILogger logger)
    {
        var user = await users.FindByEmailAsync(email);
        var created = false;
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("Не удалось создать {Email}: {Errors}",
                    email, string.Join("; ", result.Errors.Select(e => e.Description)));
                return (null, false);
            }
            created = true;
        }
        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);
        return (user, created);
    }

    private static async Task SeedDemoAccountsAsync(
        AppDbContext db, UserManager<ApplicationUser> users, string password, ILogger logger)
    {
        var (curator, curatorCreated) = await EnsureUserAsync(users, DemoCuratorEmail, password, CuratorRole, logger);
        if (curator is not null && curatorCreated)
        {
            var given = await db.Topics
                .Where(t => t.Subject == Subjects.Geometry && t.OwnerUserId == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.OwnerUserId, curator.Id));
            logger.LogInformation("Демо-куратору переданы темы по геометрии: {Count}", given);
        }

        var (newcomer, _) = await EnsureUserAsync(users, DemoNewcomerEmail, password, NewcomerRole, logger);
        if (newcomer is null)
            return;

        var student = await db.Students.FirstOrDefaultAsync(s => s.Nickname == DemoNickname);
        if (student is not null && student.UserId is null
            && !await db.Students.AnyAsync(s => s.UserId == newcomer.Id))
        {
            student.UserId = newcomer.Id;
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedCatalogAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Topics.AnyAsync(t => t.Subject == Subjects.Informatics))
            return;

        var existing = await db.Topics.Include(t => t.Questions).ToListAsync();
        var added = 0;
        var updated = 0;
        foreach (var item in TopicCatalog.Topics)
        {
            var topic = existing.FirstOrDefault(t =>
                t.Subject == item.Subject && t.Grade == item.Grade && t.Title == item.Title);
            if (topic is null)
            {
                db.Topics.Add(new Topic
                {
                    Subject = item.Subject,
                    Grade = item.Grade,
                    Semester = item.Semester,
                    SortOrder = item.SortOrder,
                    Title = item.Title,
                    Summary = item.Summary,
                    Questions = NewQuestions(item),
                });
                added++;
            }
            else if (topic.Questions.Count < item.Questions.Length)
            {
                db.Questions.RemoveRange(topic.Questions);
                await db.SaveChangesAsync();
                foreach (var question in NewQuestions(item))
                {
                    question.TopicId = topic.Id;
                    db.Questions.Add(question);
                }
                updated++;
            }
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Каталог тем: добавлено {Added}, вопросы обновлены в {Updated}", added, updated);
    }

    private static async Task SeedStudentsAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Students.AnyAsync())
            return;

        var topics = await db.Topics.ToListAsync();

        void Mark(Student student, string title, short correct)
        {
            var topic = topics.FirstOrDefault(t => t.Title == title);
            if (topic is not null)
                student.Progress.Add(new TopicProgress
                {
                    TopicId = topic.Id,
                    CorrectCount = correct,
                    TotalCount = TopicCatalog.QuestionsPerTopic,
                });
        }

        var newbie9a = new Student { Nickname = DemoNickname, Grade = 9 };
        Mark(newbie9a, "Рациональные дроби", 6);
        Mark(newbie9a, "Квадратные корни", 3);
        Mark(newbie9a, "Квадратные уравнения", 2);
        Mark(newbie9a, "Теорема Пифагора", 5);
        Mark(newbie9a, "Системы счисления", 6);

        var newbie9b = new Student { Nickname = "newbie_9b", Grade = 9 };
        Mark(newbie9b, "Квадратные уравнения", 6);

        var newbie8 = new Student { Nickname = "newbie_8", Grade = 8 };
        Mark(newbie8, "Формулы сокращённого умножения", 5);

        db.Students.AddRange(newbie9a, newbie9b, newbie8);
        await db.SaveChangesAsync();
        logger.LogInformation("Добавлены демо-ученики: {Students}", 3);
    }

    private static List<Question> NewQuestions(CatalogTopic item) =>
        item.Questions
            .Select((q, i) => new Question { QuestionText = q.Text, CorrectAnswer = q.Answer, SortOrder = (short)(i + 1) })
            .ToList();
}
