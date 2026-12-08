using BCrypt.Net;
using pr3withDB.Models;

namespace pr3withDB.DTOs;

/// <summary>
/// Статический класс-маппер для сущности User.
/// Инкапсулирует хэширование паролей при создании и обновлении.
/// </summary>
public static class UserMapper
{
    public static UserDTO ToDto(User entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new UserDTO
        {
            Id = entity.IdUsers,
            UserLogin = entity.UserLogin,
            RoleId = entity.RoleId,
            RoleName = entity.Role?.RoleName,
            UserCreatedAt = entity.UserCreatedAt
        };
    }

    public static User ToEntity(CreateUserDTO dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        return new User
        {
            UserLogin = dto.UserLogin,
            UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = dto.RoleId,
            UserCreatedAt = DateTime.UtcNow
        };
    }

    public static void ApplyUpdate(User entity, UpdateUserDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        entity.UserLogin = dto.UserLogin;
        entity.RoleId = dto.RoleId;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            entity.UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }
    }

    public static void ApplyPatch(User entity, PatchUserDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        if (dto.UserLogin != null)
        {
            entity.UserLogin = dto.UserLogin;
        }

        if (dto.RoleId.HasValue)
        {
            entity.RoleId = dto.RoleId.Value;
        }

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            entity.UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }
    }
}
