using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения корзины (GET).
/// </summary>
public class CartDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? UserLogin { get; set; }
    public DateTime CartCreatedAt { get; set; }
    public List<CartItemDTO> Items { get; set; } = new();
}

/// <summary>
/// DTO для создания корзины (POST).
/// </summary>
public class CreateCartDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int UserId { get; set; }
}

/// <summary>
/// DTO для полного обновления корзины (PUT).
/// </summary>
public class UpdateCartDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int UserId { get; set; }
}

/// <summary>
/// DTO для частичного обновления корзины (PATCH).
/// </summary>
public class PatchCartDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int? UserId { get; set; }
}
