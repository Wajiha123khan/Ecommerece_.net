using AspnetCoreMvcFull.DTOs.Category;

namespace AspnetCoreMvcFull.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(string id);
    Task<CategoryResponseDto?> GetBySlugAsync(string slug);                     // slug-based lookup
    Task<List<CategoryResponseDto>> GetByParentIdAsync(string? parentId);       // children of a parent
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);
    Task<bool> UpdateAsync(string id, UpdateCategoryDto dto);
    Task<bool> DeleteAsync(string id);
}