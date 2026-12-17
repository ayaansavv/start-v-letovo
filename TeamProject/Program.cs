using TeamProject.Components;
using TeamProject.Data;
using TeamProject.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("Default");
if (!string.IsNullOrWhiteSpace(builder.Configuration["PGHOST"]))
    connectionString = new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = builder.Configuration["PGHOST"],
        Database = builder.Configuration["PGDATABASE"],
        Username = builder.Configuration["PGUSER"],
        Password = builder.Configuration["PGPASSWORD"],
    }.ConnectionString;
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Не задана строка подключения ConnectionStrings:Default (см. appsettings.Development.json или переменные окружения).");

builder.Services.AddDbContextFactory<AppDbContext>(opt => opt.UseNpgsql(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 6;
        o.Password.RequireDigit = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireLowercase = false;
        o.User.RequireUniqueEmail = true;
        o.Lockout.MaxFailedAccessAttempts = 5;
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
builder.Services.AddCascadingAuthenticationState();

var keysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(keysPath))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keysPath));

builder.Services.AddScoped<TopicService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<NewcomerService>();
builder.Services.AddScoped<AccountService>();

builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var app = builder.Build();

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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapGet("/api/map/{subject}", async (string subject, int? grade, NewcomerService newcomers) =>
    await newcomers.GetMapAsync(Math.Clamp(grade ?? 9, 7, 11), null, subject));

app.MapHealthChecks("/health");

app.Run();
