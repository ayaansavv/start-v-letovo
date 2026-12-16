using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TeamProject.Data;

namespace TeamProject.Services;

public class RegisterModel
{
    [Required(ErrorMessage = "Придумайте ник")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Ник — от 2 до 30 символов")]
    public string Nickname { get; set; } = "";

    [Range(7, 11, ErrorMessage = "Класс — от 7 до 11")]
    public int Grade { get; set; } = 9;

    [Required(ErrorMessage = "Введите почту")]
    [EmailAddress(ErrorMessage = "Неверный формат почты")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль")]
    [MinLength(6, ErrorMessage = "Пароль — не короче 6 символов")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}

public class GradeModel
{
    [Range(7, 11, ErrorMessage = "Класс — от 7 до 11")]
    public int Grade { get; set; }
}

public class AccountService(AppDbContext db, UserManager<ApplicationUser> users, ILogger<AccountService> logger)
{
    public async Task<(ApplicationUser? User, List<string> Errors)> RegisterAsync(RegisterModel input)
    {
        var nickname = input.Nickname.Trim();
        var email = input.Email.Trim();
        if (nickname.Length < 2)
            return (null, ["Ник — от 2 до 30 символов"]);
        if (input.Grade is < 7 or > 11)
            return (null, ["Класс — от 7 до 11"]);
        if (await db.Students.AnyAsync(s => s.Nickname == nickname))
            return (null, [$"Ник «{nickname}» уже занят"]);

        await using var transaction = await db.Database.BeginTransactionAsync();

        var user = new ApplicationUser { UserName = email, Email = email };
        var created = await users.CreateAsync(user, input.Password);
        if (!created.Succeeded)
            return (null, created.Errors.Select(e => e.Description).ToList());

        await users.AddToRoleAsync(user, DbSeeder.NewcomerRole);
        db.Students.Add(new Student { Nickname = nickname, Grade = (short)input.Grade, UserId = user.Id });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (TopicService.IsUniqueViolation(ex))
        {
            return (null, [$"Ник «{nickname}» уже занят"]);
        }

        await transaction.CommitAsync();
        logger.LogInformation("Зарегистрирован новичок {Nickname}, {Grade} класс", nickname, input.Grade);
        return (user, []);
    }

    public async Task<string?> ChangeGradeAsync(string userId, int grade)
    {
        if (grade is < 7 or > 11)
            return "Класс — от 7 до 11";

        var student = await db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student is null)
            return "Профиль ученика не найден";

        student.Grade = (short)grade;
        await db.SaveChangesAsync();
        return null;
    }
}
