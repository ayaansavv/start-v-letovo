using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TeamProject.Data;

// Подготовка базы при запуске: миграции, роли, администратор, начальные данные.
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";   // переименуйте под свой проект: Student, Reader, Player...

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();

        // 1. Применяем миграции (создаём или обновляем таблицы)
        if (!db.Database.GetMigrations().Any())
        {
            logger.LogError("В проекте нет ни одной миграции. Выполните: dotnet ef migrations add InitialCreate");
            return;
        }
        await db.Database.MigrateAsync();

        // 2. Роли
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AdminRole, UserRole })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        // 3. Администратор (адрес и пароль — из настроек)
        var adminEmail = config["Seed:AdminEmail"];
        var adminPassword = config["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var result = await users.CreateAsync(admin, adminPassword);
                if (!result.Succeeded)
                {
                    logger.LogError("Не удалось создать администратора: {Errors}",
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }
            if (!await users.IsInRoleAsync(admin, AdminRole))
                await users.AddToRoleAsync(admin, AdminRole);
        }

        // 4. TODO: начальные данные вашего проекта (если таблица пустая — добавить несколько строк)
    }
}
