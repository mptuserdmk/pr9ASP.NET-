using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr3withDB.DTOs;
using pr3withDB.Models;

namespace pr3withDB.Controllers.Api;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
[AllowAnonymous]
public class OrdersApiController : ControllerBase
{
    private readonly ShopDbContext _context;

    public OrdersApiController(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Получение списка заказов с позициями и пагинацией.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = orders.Select(OrderMapper.ToDto).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Получение заказа по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDTO>> GetById(int id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.IdOrders == id);

        if (order == null)
        {
            return NotFound(new { message = $"Заказ с ID {id} не найден." });
        }

        return Ok(OrderMapper.ToDto(order));
    }

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pending", "Paid", "Shipped", "Completed", "Cancelled"
    };

    /// <summary>
    /// Создание нового заказа.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDTO>> Create([FromBody] CreateOrderDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!string.IsNullOrWhiteSpace(dto.OrderStatus) && !AllowedStatuses.Contains(dto.OrderStatus))
        {
            return BadRequest(new { message = $"Недопустимый статус заказа '{dto.OrderStatus}'. Допустимые: Pending, Paid, Shipped, Completed, Cancelled." });
        }

        var user = await _context.Users.FindAsync(dto.UserId);
        if (user == null)
        {
            return BadRequest(new { message = $"Пользователь с ID {dto.UserId} не найден." });
        }

        var order = OrderMapper.ToEntity(dto);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        await _context.Entry(order).Reference(o => o.User).LoadAsync();

        var createdDto = OrderMapper.ToDto(order);
        return CreatedAtAction(nameof(GetById), new { id = order.IdOrders }, createdDto);
    }

    /// <summary>
    /// Полное обновление заказа (PUT).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!AllowedStatuses.Contains(dto.OrderStatus))
        {
            return BadRequest(new { message = $"Недопустимый статус заказа '{dto.OrderStatus}'. Допустимые: Pending, Paid, Shipped, Completed, Cancelled." });
        }

        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(new { message = $"Заказ с ID {id} не найден." });
        }

        if (!await _context.Users.AnyAsync(u => u.IdUsers == dto.UserId))
        {
            return BadRequest(new { message = $"Пользователь с ID {dto.UserId} не найден." });
        }

        OrderMapper.ApplyUpdate(order, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Частичное обновление заказа (PATCH).
    /// </summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchOrderDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!string.IsNullOrWhiteSpace(dto.OrderStatus) && !AllowedStatuses.Contains(dto.OrderStatus))
        {
            return BadRequest(new { message = $"Недопустимый статус заказа '{dto.OrderStatus}'. Допустимые: Pending, Paid, Shipped, Completed, Cancelled." });
        }

        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(new { message = $"Заказ с ID {id} не найден." });
        }

        if (dto.UserId.HasValue && !await _context.Users.AnyAsync(u => u.IdUsers == dto.UserId.Value))
        {
            return BadRequest(new { message = $"Пользователь с ID {dto.UserId.Value} не найден." });
        }

        OrderMapper.ApplyPatch(order, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаление заказа по идентификатору.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.IdOrders == id);

        if (order == null)
        {
            return NotFound(new { message = $"Заказ с ID {id} не найден." });
        }

        if (order.OrderItems.Any())
        {
            _context.OrderItems.RemoveRange(order.OrderItems);
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
