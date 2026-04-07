using AspnetCoreMvcFull.Models;
namespace AspnetCoreMvcFull.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(string id);
    Task<Category?> GetBySlugAsync(string slug); // extra: slug lookup
    Task<List<Category>> GetByParentIdAsync(string? parentId); // extra: tree traversal
    Task<Category> CreateAsync(Category category);
    Task<bool> UpdateAsync(string id, Category category);
    Task<bool> DeleteAsync(string id);

}
