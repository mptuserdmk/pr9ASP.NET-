using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr3withDB.DTOs;
using pr3withDB.Models;

namespace pr3withDB.Controllers.Api;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
[AllowAnonymous]
public class UsersApiController : ControllerBase
{
    private readonly ShopDbContext _context;

    public UsersApiController(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Получение списка пользователей с пагинацией.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var users = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .OrderBy(u => u.IdUsers)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = users.Select(UserMapper.ToDto).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Получение пользователя по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDTO>> GetById(int id)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.IdUsers == id);

        if (user == null)
        {
            return NotFound(new { message = $"Пользователь с ID {id} не найден." });
        }

        return Ok(UserMapper.ToDto(user));
    }

    /// <summary>
    /// Создание нового пользователя.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDTO>> Create([FromBody] CreateUserDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await _context.Users.AnyAsync(u => u.UserLogin == dto.UserLogin))
        {
            return BadRequest(new { message = $"Пользователь с логином '{dto.UserLogin}' уже существует." });
        }

        var roleExists = await _context.Roles.AnyAsync(r => r.IdRoles == dto.RoleId);
        if (!roleExists)
        {
            return BadRequest(new { message = $"Роль с ID {dto.RoleId} не существует." });
        }

        var user = UserMapper.ToEntity(dto);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Загружаем навигационное свойство Role для DTO
        await _context.Entry(user).Reference(u => u.Role).LoadAsync();

        var createdDto = UserMapper.ToDto(user);
        return CreatedAtAction(nameof(GetById), new { id = user.IdUsers }, createdDto);
    }

    /// <summary>
    /// Полное обновление пользователя (PUT).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"Пользователь с ID {id} не найден." });
        }

        if (await _context.Users.AnyAsync(u => u.UserLogin == dto.UserLogin && u.IdUsers != id))
        {
            return BadRequest(new { message = $"Пользователь с логином '{dto.UserLogin}' уже существует." });
        }

        var roleExists = await _context.Roles.AnyAsync(r => r.IdRoles == dto.RoleId);
        if (!roleExists)
        {
            return BadRequest(new { message = $"Роль с ID {dto.RoleId} не существует." });
        }

        UserMapper.ApplyUpdate(user, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Частичное обновление пользователя (PATCH).
    /// </summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchUserDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"Пользователь с ID {id} не найден." });
        }

        if (dto.UserLogin != null && await _context.Users.AnyAsync(u => u.UserLogin == dto.UserLogin && u.IdUsers != id))
        {
            return BadRequest(new { message = $"Пользователь с логином '{dto.UserLogin}' уже существует." });
        }

        if (dto.RoleId.HasValue && !await _context.Roles.AnyAsync(r => r.IdRoles == dto.RoleId.Value))
        {
            return BadRequest(new { message = $"Роль с ID {dto.RoleId.Value} не существует." });
        }

        UserMapper.ApplyPatch(user, dto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаление пользователя по идентификатору.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users
            .Include(u => u.Orders)
            .Include(u => u.Cart)
            .FirstOrDefaultAsync(u => u.IdUsers == id);

        if (user == null)
        {
            return NotFound(new { message = $"Пользователь с ID {id} не найден." });
        }

        if (user.UserLogin == "admin")
        {
            return BadRequest(new { message = "Нельзя удалить системного администратора 'admin'." });
        }

        if (user.Orders.Any())
        {
            return BadRequest(new { message = "Нельзя удалить пользователя, имеющего связанные заказы." });
        }

        if (user.Cart != null)
        {
            _context.Carts.Remove(user.Cart);
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
