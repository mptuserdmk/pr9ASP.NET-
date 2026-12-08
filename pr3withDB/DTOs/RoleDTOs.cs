using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения данных о роли (GET).
/// </summary>
public class RoleDTO
{
    public int Id { get; set; }
    public string RoleName { get; set; } = null!;
}

/// <summary>
/// DTO для создания новой роли (POST).
/// </summary>
public class CreateRoleDTO
{
    [Required(ErrorMessage = "Название роли обязательно.")]
    [StringLength(50, ErrorMessage = "Название роли не может превышать 50 символов.")]
    public string RoleName { get; set; } = null!;
}

/// <summary>
/// DTO для полного обновления роли (PUT).
/// </summary>
public class UpdateRoleDTO
{
    [Required(ErrorMessage = "Название роли обязательно.")]
    [StringLength(50, ErrorMessage = "Название роли не может превышать 50 символов.")]
    public string RoleName { get; set; } = null!;
}

/// <summary>
/// DTO для частичного обновления роли (PATCH).
/// </summary>
public class PatchRoleDTO
{
    [StringLength(50, ErrorMessage = "Название роли не может превышать 50 символов.")]
    public string? RoleName { get; set; }
}
