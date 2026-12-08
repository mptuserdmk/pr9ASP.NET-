using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения элемента корзины (GET).
/// </summary>
public class CartItemDTO
{
    public int Id { get; set; }
    public int? CartId { get; set; }
    public string UserId { get; set; } = null!;
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public decimal? ProductPrice { get; set; }
    public int CartItemQuantity { get; set; }
}

/// <summary>
/// DTO для добавления элемента в корзину (POST).
/// </summary>
public class CreateCartItemDTO
{
    public int? CartId { get; set; }

    [Required(ErrorMessage = "Идентификатор пользователя обязателен.")]
    public string UserId { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор товара.")]
    public int ProductId { get; set; }

    [Range(1, 10000, ErrorMessage = "Количество товара должно быть не менее 1.")]
    public int CartItemQuantity { get; set; } = 1;
}

/// <summary>
/// DTO для полного обновления элемента корзины (PUT).
/// </summary>
public class UpdateCartItemDTO
{
    public int? CartId { get; set; }

    [Required(ErrorMessage = "Идентификатор пользователя обязателен.")]
    public string UserId { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор товара.")]
    public int ProductId { get; set; }

    [Range(1, 10000, ErrorMessage = "Количество товара должно быть не менее 1.")]
    public int CartItemQuantity { get; set; }
}

/// <summary>
/// DTO для частичного обновления элемента корзины (PATCH).
/// </summary>
public class PatchCartItemDTO
{
    [Range(1, 10000, ErrorMessage = "Количество товара должно быть не менее 1.")]
    public int? CartItemQuantity { get; set; }

    public int? CartId { get; set; }
}
