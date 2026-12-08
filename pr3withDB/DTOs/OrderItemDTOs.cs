using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения позиции заказа (GET).
/// </summary>
public class OrderItemDTO
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int OrderItemQuantity { get; set; }
    public decimal OrderItemPriceAtPurchase { get; set; }
}

/// <summary>
/// DTO для создания позиции заказа (POST).
/// </summary>
public class CreateOrderItemDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор заказа.")]
    public int OrderId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор товара.")]
    public int ProductId { get; set; }

    [Range(1, 10000, ErrorMessage = "Количество должно быть от 1 до 10 000.")]
    public int OrderItemQuantity { get; set; }

    [Range(0.01, 1000000.00, ErrorMessage = "Цена товара должна быть положительной (от 0.01).")]
    public decimal OrderItemPriceAtPurchase { get; set; }
}

/// <summary>
/// DTO для полного обновления позиции заказа (PUT).
/// </summary>
public class UpdateOrderItemDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор заказа.")]
    public int OrderId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор товара.")]
    public int ProductId { get; set; }

    [Range(1, 10000, ErrorMessage = "Количество должно быть от 1 до 10 000.")]
    public int OrderItemQuantity { get; set; }

    [Range(0.01, 1000000.00, ErrorMessage = "Цена товара должна быть положительной (от 0.01).")]
    public decimal OrderItemPriceAtPurchase { get; set; }
}

/// <summary>
/// DTO для частичного обновления позиции заказа (PATCH).
/// </summary>
public class PatchOrderItemDTO
{
    [Range(1, 10000, ErrorMessage = "Количество должно быть от 1 до 10 000.")]
    public int? OrderItemQuantity { get; set; }

    [Range(0.01, 1000000.00, ErrorMessage = "Цена товара должна быть положительной (от 0.01).")]
    public decimal? OrderItemPriceAtPurchase { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор товара.")]
    public int? ProductId { get; set; }
}
