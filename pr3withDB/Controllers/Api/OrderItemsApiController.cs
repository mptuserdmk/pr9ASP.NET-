using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr3withDB.DTOs;
using pr3withDB.Models;

namespace pr3withDB.Controllers.Api;

[ApiController]
[Route("api/order-items")]
[Produces("application/json")]
[AllowAnonymous]
public class OrderItemsApiController : ControllerBase
{
    private readonly ShopDbContext _context;

    public OrderItemsApiController(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Получение списка позиций заказов с пагинацией.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderItemDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderItemDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var items = await _context.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .OrderBy(oi => oi.IdOrderItems)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = items.Select(OrderItemMapper.ToDto).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Получение позиции заказа по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderItemDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderItemDTO>> GetById(int id)
    {
        var item = await _context.OrderItems
            .AsNoTracking()
            .Include(oi => oi.Product)
            .FirstOrDefaultAsync(oi => oi.IdOrderItems == id);

        if (item == null)
        {
            return NotFound(new { message = $"Позиция заказа с ID {id} не найдена." });
        }

        return Ok(OrderItemMapper.ToDto(item));
    }

    /// <summary>
    /// Создание новой позиции заказа.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderItemDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderItemDTO>> Create([FromBody] CreateOrderItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var order = await _context.Orders.FindAsync(dto.OrderId);
        if (order == null)
        {
            return BadRequest(new { message = $"Заказ с ID {dto.OrderId} не найден." });
        }

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
        {
            return BadRequest(new { message = $"Товар с ID {dto.ProductId} не найден." });
        }

        var item = OrderItemMapper.ToEntity(dto);
        _context.OrderItems.Add(item);
        await _context.SaveChangesAsync();

        await _context.Entry(item).Reference(oi => oi.Product).LoadAsync();

        var createdDto = OrderItemMapper.ToDto(item);
        return CreatedAtAction(nameof(GetById), new { id = item.IdOrderItems }, createdDto);
    }

    /// <summary>
    /// Полное обновление позиции заказа (PUT).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var item = await _context.OrderItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Позиция заказа с ID {id} не найдена." });
        }

        if (!await _context.Orders.AnyAsync(o => o.IdOrders == dto.OrderId))
        {
            return BadRequest(new { message = $"Заказ с ID {dto.OrderId} не найден." });
        }

        if (!await _context.Products.AnyAsync(p => p.IdProducts == dto.ProductId))
        {
            return BadRequest(new { message = $"Товар с ID {dto.ProductId} не найден." });
        }

        OrderItemMapper.ApplyUpdate(item, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Частичное обновление позиции заказа (PATCH).
    /// </summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchOrderItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var item = await _context.OrderItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Позиция заказа с ID {id} не найдена." });
        }

        if (dto.ProductId.HasValue && !await _context.Products.AnyAsync(p => p.IdProducts == dto.ProductId.Value))
        {
            return BadRequest(new { message = $"Товар с ID {dto.ProductId.Value} не найден." });
        }

        OrderItemMapper.ApplyPatch(item, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаление позиции заказа по идентификатору.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.OrderItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Позиция заказа с ID {id} не найдена." });
        }

        _context.OrderItems.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
