using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr3withDB.DTOs;
using pr3withDB.Models;

namespace pr3withDB.Controllers.Api;

[ApiController]
[Route("api/cart-items")]
[Produces("application/json")]
[AllowAnonymous]
public class CartItemsApiController : ControllerBase
{
    private readonly ShopDbContext _context;

    public CartItemsApiController(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Получение списка элементов корзины с пагинацией.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CartItemDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CartItemDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var items = await _context.CartItems
            .AsNoTracking()
            .Include(ci => ci.Product)
            .OrderBy(ci => ci.IdCartItems)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = items.Select(CartItemMapper.ToDto).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Получение элемента корзины по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CartItemDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartItemDTO>> GetById(int id)
    {
        var item = await _context.CartItems
            .AsNoTracking()
            .Include(ci => ci.Product)
            .FirstOrDefaultAsync(ci => ci.IdCartItems == id);

        if (item == null)
        {
            return NotFound(new { message = $"Элемент корзины с ID {id} не найден." });
        }

        return Ok(CartItemMapper.ToDto(item));
    }

    /// <summary>
    /// Добавление элемента в корзину.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CartItemDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CartItemDTO>> Create([FromBody] CreateCartItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
        {
            return BadRequest(new { message = $"Товар с ID {dto.ProductId} не найден." });
        }

        if (dto.CartId.HasValue && !await _context.Carts.AnyAsync(c => c.IdCarts == dto.CartId.Value))
        {
            return BadRequest(new { message = $"Корзина с ID {dto.CartId.Value} не найдена." });
        }

        var item = CartItemMapper.ToEntity(dto);
        _context.CartItems.Add(item);
        await _context.SaveChangesAsync();

        await _context.Entry(item).Reference(ci => ci.Product).LoadAsync();

        var createdDto = CartItemMapper.ToDto(item);
        return CreatedAtAction(nameof(GetById), new { id = item.IdCartItems }, createdDto);
    }

    /// <summary>
    /// Полное обновление элемента корзины (PUT).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCartItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var item = await _context.CartItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Элемент корзины с ID {id} не найден." });
        }

        if (!await _context.Products.AnyAsync(p => p.IdProducts == dto.ProductId))
        {
            return BadRequest(new { message = $"Товар с ID {dto.ProductId} не найден." });
        }

        if (dto.CartId.HasValue && !await _context.Carts.AnyAsync(c => c.IdCarts == dto.CartId.Value))
        {
            return BadRequest(new { message = $"Корзина с ID {dto.CartId.Value} не найдена." });
        }

        CartItemMapper.ApplyUpdate(item, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Частичное обновление элемента корзины (PATCH).
    /// </summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchCartItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var item = await _context.CartItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Элемент корзины с ID {id} не найден." });
        }

        if (dto.CartId.HasValue && !await _context.Carts.AnyAsync(c => c.IdCarts == dto.CartId.Value))
        {
            return BadRequest(new { message = $"Корзина с ID {dto.CartId.Value} не найдена." });
        }

        CartItemMapper.ApplyPatch(item, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаление элемента из корзины.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.CartItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = $"Элемент корзины с ID {id} не найден." });
        }

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
