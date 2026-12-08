using System.ComponentModel.DataAnnotations;

namespace pr3withDB.DTOs;

/// <summary>
/// DTO для чтения заказа (GET).
/// </summary>
public class OrderDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? UserLogin { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal OrderTotalAmount { get; set; }
    public string OrderStatus { get; set; } = null!;
    public List<OrderItemDTO> OrderItems { get; set; } = new();
}

/// <summary>
/// DTO для создания заказа (POST).
/// </summary>
public class CreateOrderDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int UserId { get; set; }

    [Range(0, 10000000.00, ErrorMessage = "Сумма заказа должна быть неотрицательной.")]
    public decimal OrderTotalAmount { get; set; } = 0;

    [StringLength(50, ErrorMessage = "Статус не может превышать 50 символов.")]
    public string OrderStatus { get; set; } = "Pending";
}

/// <summary>
/// DTO для полного обновления заказа (PUT).
/// </summary>
public class UpdateOrderDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int UserId { get; set; }

    [Range(0, 10000000.00, ErrorMessage = "Сумма заказа должна быть неотрицательной.")]
    public decimal OrderTotalAmount { get; set; }

    [Required(ErrorMessage = "Статус заказа обязателен.")]
    [StringLength(50, ErrorMessage = "Статус не может превышать 50 символов.")]
    public string OrderStatus { get; set; } = null!;
}

/// <summary>
/// DTO для частичного обновления заказа (PATCH).
/// </summary>
public class PatchOrderDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный идентификатор пользователя.")]
    public int? UserId { get; set; }

    [Range(0, 10000000.00, ErrorMessage = "Сумма заказа должна быть неотрицательной.")]
    public decimal? OrderTotalAmount { get; set; }

    [StringLength(50, ErrorMessage = "Статус не может превышать 50 символов.")]
    public string? OrderStatus { get; set; }
}
