using pr3withDB.Models;

namespace pr3withDB.DTOs;

/// <summary>
/// Статический класс-маппер для преобразования между Entity Category и её DTO.
/// </summary>
public static class CategoryMapper
{
    public static CategoryDTO ToDto(Category entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new CategoryDTO
        {
            Id = entity.IdCategories,
            CategoryName = entity.CategoryName,
            CategoryDescription = entity.CategoryDescription
        };
    }

    public static Category ToEntity(CreateCategoryDTO dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        return new Category
        {
            CategoryName = dto.CategoryName,
            CategoryDescription = dto.CategoryDescription
        };
    }

    public static void ApplyUpdate(Category entity, UpdateCategoryDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        entity.CategoryName = dto.CategoryName;
        entity.CategoryDescription = dto.CategoryDescription;
    }

    public static void ApplyPatch(Category entity, PatchCategoryDTO dto)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        if (dto.CategoryName != null)
        {
            entity.CategoryName = dto.CategoryName;
        }

        if (dto.CategoryDescription != null)
        {
            entity.CategoryDescription = dto.CategoryDescription;
        }
    }
}
