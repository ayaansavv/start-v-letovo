using TeamProject.Components;
using TeamProject.Data;
using TeamProject.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Сервисы (DI-контейнер) ----------

// Blazor: компоненты + интерактивность через SignalR
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// База данных. Фабрика — потому что в Interactive Server нужен
// новый короткоживущий DbContext на каждую операцию.
var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Не задана строка подключения ConnectionStrings:Default (см. appsettings.Development.json или переменные окружения).");

builder.Services.AddDbContextFactory<AppDbContext>(opt => opt.UseNpgsql(connectionString));
// Обычный (scoped) DbContext тоже нужен — его использует Identity
builder.Services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

// Пользователи и роли (ASP.NET Core Identity) + cookie входа
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 6;          // учебные настройки; в реальном проекте строже
        o.Password.RequireDigit = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireLowercase = false;    // иначе пароль русскими буквами или из цифр не примется
        o.User.RequireUniqueEmail = true;
        o.Lockout.MaxFailedAccessAttempts = 5;  // блокировка после 5 неверных паролей
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddErrorDescriber<RussianIdentityErrorDescriber>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/account/login";
    o.AccessDeniedPath = "/account/access-denied";
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState(); // текущий пользователь доступен всем компонентам

// Ключи шифрования cookie. В Docker храним их в томе, иначе после
// пересоздания контейнера все пользователи «вылетят» из системы.
var keysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(keysPath))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keysPath));

// Наши сервисы (урок 5)
builder.Services.AddScoped<TopicService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<NewcomerService>();

builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var app = builder.Build();

// ---------- 2. Подготовка базы данных ----------
try
{
    await DbSeeder.SeedAsync(app.Services, app.Configuration, app.Logger);
}
catch (Npgsql.NpgsqlException ex)
{
    app.Logger.LogCritical(ex,
        "Нет связи с PostgreSQL. Проверьте: 1) сервер PostgreSQL запущен; 2) пользователь и база созданы (db/create-team-user.sql); 3) пароль в строке подключения верный.");
    throw;
}
catch (InvalidOperationException ex) when (ex.Message.Contains("pending changes"))
{
    app.Logger.LogCritical(ex,
        "Модель изменилась, а миграции нет. Выполните: dotnet ef migrations add ОписаниеИзменения --project TeamProject");
    throw;
}

// ---------- 3. Конвейер middleware (порядок важен!) ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAuthentication();   // кто ты?
app.UseAuthorization();    // что тебе можно?
app.UseAntiforgery();      // защита форм от CSRF

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Выход из системы: POST-запрос из формы в меню
app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapHealthChecks("/health");

app.Run();
