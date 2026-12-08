using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения данных о категории (GET).
/// </summary>
public class CategoryDTO
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = null!;
    public string? CategoryDescription { get; set; }
}

/// <summary>
/// DTO для создания новой категории (POST).
/// </summary>
public class CreateCategoryDTO
{
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, ErrorMessage = "Название категории не может превышать 100 символов.")]
    public string CategoryName { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Описание не может превышать 500 символов.")]
    public string? CategoryDescription { get; set; }
}

/// <summary>
/// DTO для полного обновления категории (PUT).
/// </summary>
public class UpdateCategoryDTO
{
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, ErrorMessage = "Название категории не может превышать 100 символов.")]
    public string CategoryName { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Описание не может превышать 500 символов.")]
    public string? CategoryDescription { get; set; }
}

/// <summary>
/// DTO для частичного обновления категории (PATCH).
/// </summary>
public class PatchCategoryDTO
{
    [StringLength(100, ErrorMessage = "Название категории не может превышать 100 символов.")]
    public string? CategoryName { get; set; }

    [StringLength(500, ErrorMessage = "Описание не может превышать 500 символов.")]
    public string? CategoryDescription { get; set; }
}
