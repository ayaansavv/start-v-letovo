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

        await SeedTopicsAsync(db, logger);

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

    private static async Task SeedTopicsAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Topics.AnyAsync())
            return;

        const string M = Subjects.Math, G = Subjects.Geometry;

        var topics = new List<Topic>
        {
            NewTopic(M, 7, 2, 1, "Формулы сокращённого умножения", "Квадрат суммы и разности, разность квадратов", null,
                ("(x + 3)² = x² + 6x + ? Впишите число.", "9")),
            NewTopic(M, 8, 1, 1, "Рациональные дроби", "Сокращение, сложение и умножение дробей с переменными", null,
                ("Найдите значение (x² − 9) / (x − 3) при x = 7.", "10"),
                ("Сократите дробь 12a / (4a), a ≠ 0. Чему она равна?", "3")),
            NewTopic(M, 8, 1, 2, "Квадратные корни", "Свойства арифметического квадратного корня", null,
                ("Вычислите √144.", "12"),
                ("Вычислите √50 · √2.", "10")),
            NewTopic(M, 8, 2, 1, "Квадратные уравнения", "Дискриминант и теорема Виета",
                "https://ru.wikipedia.org/wiki/Квадратное_уравнение",
                ("Найдите больший корень уравнения x² − 5x + 6 = 0.", "3"),
                ("Сколько действительных корней у уравнения x² + 4 = 0?", "0")),
            NewTopic(M, 8, 2, 2, "Линейные неравенства", "Решение неравенств и их систем", null,
                ("Найдите наименьшее целое решение неравенства 2x − 3 > 5.", "5")),
            NewTopic(M, 8, 2, 3, "Степень с целым показателем", "Отрицательная степень и её свойства", null,
                ("Вычислите 2⁻³ · 16.", "2")),
            NewTopic(G, 8, 1, 1, "Четырёхугольники", "Параллелограмм, ромб, трапеция", null,
                ("Чему равна сумма углов выпуклого четырёхугольника (в градусах)?", "360")),
            NewTopic(G, 8, 1, 2, "Площади фигур", "Площадь треугольника, параллелограмма и трапеции", null,
                ("Найдите площадь прямоугольного треугольника с катетами 6 и 8.", "24")),
            NewTopic(G, 8, 1, 3, "Теорема Пифагора", "Связь катетов и гипотенузы",
                "https://ru.wikipedia.org/wiki/Теорема_Пифагора",
                ("Катеты прямоугольного треугольника равны 3 и 4. Найдите гипотенузу.", "5"),
                ("Гипотенуза равна 13, один катет равен 5. Найдите другой катет.", "12")),
            NewTopic(G, 8, 2, 1, "Подобные треугольники", "Признаки подобия и отношение площадей", null,
                ("Коэффициент подобия треугольников равен 3, площадь меньшего — 5. Найдите площадь большего.", "45")),
            NewTopic(G, 8, 2, 2, "Окружность", "Вписанные и центральные углы", null,
                ("Вписанный угол опирается на дугу 100°. Чему равен угол (в градусах)?", "50")),
            NewTopic(M, 9, 1, 1, "Схема Горнера", "Деление многочлена на (x − a)", null,
                ("Найдите остаток от деления x³ − 2x + 1 на (x − 2).", "5")),
        };
        db.Topics.AddRange(topics);

        Topic ByTitle(string title) => topics.First(t => t.Title == title);

        var newbie9a = new Student { Nickname = DemoNickname, Grade = 9 };
        newbie9a.Progress.Add(new TopicProgress { Topic = ByTitle("Рациональные дроби"), CorrectCount = 2, TotalCount = 2 });
        newbie9a.Progress.Add(new TopicProgress { Topic = ByTitle("Квадратные корни"), CorrectCount = 1, TotalCount = 2 });
        newbie9a.Progress.Add(new TopicProgress { Topic = ByTitle("Квадратные уравнения"), CorrectCount = 0, TotalCount = 2 });
        newbie9a.Progress.Add(new TopicProgress { Topic = ByTitle("Теорема Пифагора"), CorrectCount = 2, TotalCount = 2 });

        var newbie9b = new Student { Nickname = "newbie_9b", Grade = 9 };
        newbie9b.Progress.Add(new TopicProgress { Topic = ByTitle("Квадратные уравнения"), CorrectCount = 2, TotalCount = 2 });

        var newbie8 = new Student { Nickname = "newbie_8", Grade = 8 };
        newbie8.Progress.Add(new TopicProgress { Topic = ByTitle("Формулы сокращённого умножения"), CorrectCount = 1, TotalCount = 1 });

        db.Students.AddRange(newbie9a, newbie9b, newbie8);

        await db.SaveChangesAsync();
        logger.LogInformation("Добавлены начальные данные: {Topics} тем, {Students} ученика",
            topics.Count, 3);
    }

    private static Topic NewTopic(string subject, short grade, short semester, short sortOrder,
        string title, string summary, string? readMoreUrl, params (string Text, string Answer)[] questions) =>
        new()
        {
            Subject = subject,
            Grade = grade,
            Semester = semester,
            SortOrder = sortOrder,
            Title = title,
            Summary = summary,
            ReadMoreUrl = readMoreUrl,
            Questions = questions
                .Select((q, i) => new Question { QuestionText = q.Text, CorrectAnswer = q.Answer, SortOrder = (short)(i + 1) })
                .ToList(),
        };
}
