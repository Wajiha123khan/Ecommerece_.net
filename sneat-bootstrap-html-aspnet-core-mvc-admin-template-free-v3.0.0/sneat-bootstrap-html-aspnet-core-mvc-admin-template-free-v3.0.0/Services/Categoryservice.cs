using AutoMapper;
using AspnetCoreMvcFull.DTOs.Category;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using AspnetCoreMvcFull.Services.Interfaces;
 
namespace AspnetCoreMvcFull.Services;
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;  // talks to the database
    private readonly IMapper _mapper;                  // converts between Model ↔ DTO

    public CategoryService(ICategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

     // ── Read ────────────────────────────────────────────────────────────────
      // Get all categories from DB and map each Model → ResponseDto
    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return _mapper.Map<List<CategoryResponseDto>>(categories);
    }
    // Get one category by ObjectId; return null if not found
    public async Task<CategoryResponseDto?> GetByIdAsync(string id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category is null ? null : _mapper.Map<CategoryResponseDto>(category);
    }
    // Get one category by its slug (e.g. "mobile-phones"); return null if not found
    public async Task<CategoryResponseDto?> GetBySlugAsync(string slug)
    {
        var category = await _repository.GetBySlugAsync(slug);
        return category is null ? null : _mapper.Map<CategoryResponseDto>(category);
    }
    // Get all direct children of parentId; pass null to get root categories
    public async Task<List<CategoryResponseDto>> GetByParentIdAsync(string? parentId)
    {
        var categories = await _repository.GetByParentIdAsync(parentId);
        return _mapper.Map<List<CategoryResponseDto>>(categories);
    }


    // ── Write ───────────────────────────────────────────────────────────────

    // Map CreateDto → Model, set timestamps, save to DB, return ResponseDto
    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        category.CreatedAt = DateTime.UtcNow;
        category.UpdatedAt = DateTime.UtcNow;
 
        var created = await _repository.CreateAsync(category);
        return _mapper.Map<CategoryResponseDto>(created);
    }

    // Load existing document → apply DTO changes → update timestamp → save
    public async Task<bool> UpdateAsync(string id, UpdateCategoryDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;
 
        _mapper.Map(dto, existing);           // copy DTO fields onto the existing model
        existing.UpdatedAt = DateTime.UtcNow;
 
        return await _repository.UpdateAsync(id, existing);
    }

    // Delegate delete to repository; returns false if document not found
    public async Task<bool> DeleteAsync(string id)
    {
        return await _repository.DeleteAsync(id);
    }
}

