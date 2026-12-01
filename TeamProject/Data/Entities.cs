using System.ComponentModel.DataAnnotations;

namespace TeamProject.Data;

// ============================================================
//  Здесь будут сущности вашего проекта (урок 4).
//  Образец — файл Data/Entities.cs в демо-проекте Arena.
//
//  Шаблон сущности:
//
//  public class Book
//  {
//      public int Id { get; set; }                       // первичный ключ
//
//      [Required, MaxLength(200)]
//      public string Title { get; set; } = "";           // обязательная строка
//
//      public int AuthorId { get; set; }                 // внешний ключ
//      public Author Author { get; set; } = null!;       // навигационное свойство
//
//      public string? OwnerUserId { get; set; }          // связь с пользователем (урок 6)
//
//      public DateTime CreatedAt { get; set; } = DateTime.UtcNow;   // время — только UTC
//  }
//
//  После добавления сущности:
//   1) добавьте DbSet в AppDbContext.cs;
//   2) dotnet ef migrations add AddBooks --project TeamProject
//   3) запустите приложение — миграция применится сама.
// ============================================================
