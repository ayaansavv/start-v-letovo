using Microsoft.AspNetCore.Identity;

namespace TeamProject.Data;

// Пользователь системы (логин, хеш пароля, роли хранит ASP.NET Core Identity).
// Сюда можно добавлять свои поля, например отображаемое имя.
public class ApplicationUser : IdentityUser
{
}
