using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr3withDB.DTOs;
using pr3withDB.Models;

namespace pr3withDB.Controllers.Api;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
[AllowAnonymous]
public class CategoriesApiController : ControllerBase
{
    private readonly ShopDbContext _context;

    public CategoriesApiController(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Получение списка категорий с пагинацией и сортировкой по Id.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.IdCategories)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = categories.Select(CategoryMapper.ToDto).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Получение категории по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDTO>> GetById(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategories == id);

        if (category == null)
        {
            return NotFound(new { message = $"Категория с ID {id} не найдена." });
        }

        return Ok(CategoryMapper.ToDto(category));
    }

    /// <summary>
    /// Создание новой категории.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryDTO>> Create([FromBody] CreateCategoryDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await _context.Categories.AnyAsync(c => c.CategoryName == dto.CategoryName))
        {
            return BadRequest(new { message = $"Категория с названием '{dto.CategoryName}' уже существует." });
        }

        var category = CategoryMapper.ToEntity(dto);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var createdDto = CategoryMapper.ToDto(category);
        return CreatedAtAction(nameof(GetById), new { id = category.IdCategories }, createdDto);
    }

    /// <summary>
    /// Полное обновление категории (PUT).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound(new { message = $"Категория с ID {id} не найдена." });
        }

        if (await _context.Categories.AnyAsync(c => c.CategoryName == dto.CategoryName && c.IdCategories != id))
        {
            return BadRequest(new { message = $"Категория с названием '{dto.CategoryName}' уже существует." });
        }

        CategoryMapper.ApplyUpdate(category, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Частичное обновление категории (PATCH).
    /// </summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchCategoryDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound(new { message = $"Категория с ID {id} не найдена." });
        }

        if (dto.CategoryName != null && await _context.Categories.AnyAsync(c => c.CategoryName == dto.CategoryName && c.IdCategories != id))
        {
            return BadRequest(new { message = $"Категория с названием '{dto.CategoryName}' уже существует." });
        }

        CategoryMapper.ApplyPatch(category, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаление категории по идентификатору.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.IdCategories == id);

        if (category == null)
        {
            return NotFound(new { message = $"Категория с ID {id} не найдена." });
        }

        if (category.Products.Any())
        {
            return BadRequest(new { message = "Нельзя удалить категорию, к которой привязаны товары." });
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
