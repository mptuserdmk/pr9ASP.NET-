using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения данных пользователя (GET).
/// Хэш пароля исключён в целях безопасности.
/// </summary>
public class UserDTO
{
    public int Id { get; set; }
    public string UserLogin { get; set; } = null!;
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    public DateTime UserCreatedAt { get; set; }
}

/// <summary>
/// DTO для создания нового пользователя (POST).
/// </summary>
public class CreateUserDTO
{
    [Required(ErrorMessage = "Логин пользователя обязателен.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть длиной от 3 до 50 символов.")]
    public string UserLogin { get; set; } = null!;

    [Required(ErrorMessage = "Пароль обязателен.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен быть длиной не менее 4 символов.")]
    public string Password { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор роли.")]
    public int RoleId { get; set; }
}

/// <summary>
/// DTO для полного обновления пользователя (PUT).
/// </summary>
public class UpdateUserDTO
{
    [Required(ErrorMessage = "Логин пользователя обязателен.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть длиной от 3 до 50 символов.")]
    public string UserLogin { get; set; } = null!;

    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен быть длиной не менее 4 символов.")]
    public string? Password { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор роли.")]
    public int RoleId { get; set; }
}

/// <summary>
/// DTO для частичного обновления пользователя (PATCH).
/// </summary>
public class PatchUserDTO
{
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть длиной от 3 до 50 символов.")]
    public string? UserLogin { get; set; }

    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен быть длиной не менее 4 символов.")]
    public string? Password { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор роли.")]
    public int? RoleId { get; set; }
}
