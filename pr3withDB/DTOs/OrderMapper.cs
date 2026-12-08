using pr3withDB.Models;

namespace pr3withDB.DTOs;

/// <summary>
/// Статический класс-маппер для Order.
/// </summary>
public static class OrderMapper
{
    public static OrderDTO ToDto(Order entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new OrderDTO
        {
            Id = entity.IdOrders,
            UserId = entity.UserId,
            UserLogin = entity.User?.UserLogin,
            OrderDate = entity.OrderDate,
            OrderTotalAmount = entity.OrderTotalAmount,
            OrderStatus = entity.OrderStatus,
            OrderItems = entity.OrderItems?.Select(OrderItemMapper.ToDto).ToList() ?? new List<OrderItemDTO>()
        };
    }

    public static Order ToEntity(CreateOrderDTO dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        return new Order
        {
            UserId = dto.UserId,
            OrderDate = DateTime.UtcNow,
            OrderTotalAmount = dto.OrderTotalAmount,
            OrderStatus = string.IsNullOrWhiteSpace(dto.OrderStatus) ? "Pending" : dto.OrderStatus
        };
    }

    public static void ApplyUpdate(Order entity, UpdateOrderDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        entity.UserId = dto.UserId;
        entity.OrderTotalAmount = dto.OrderTotalAmount;
        entity.OrderStatus = dto.OrderStatus;
    }

    public static void ApplyPatch(Order entity, PatchOrderDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        if (dto.UserId.HasValue)
        {
            entity.UserId = dto.UserId.Value;
        }

        if (dto.OrderTotalAmount.HasValue)
        {
            entity.OrderTotalAmount = dto.OrderTotalAmount.Value;
        }

        if (!string.IsNullOrWhiteSpace(dto.OrderStatus))
        {
            entity.OrderStatus = dto.OrderStatus;
        }
    }
}
