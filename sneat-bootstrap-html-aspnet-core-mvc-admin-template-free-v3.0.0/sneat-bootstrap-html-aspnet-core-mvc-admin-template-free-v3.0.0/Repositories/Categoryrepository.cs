using MongoDB.Driver;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
 
namespace AspnetCoreMvcFull.Repositories;

public class CategoryRepository : ICategoryRepository
{

    private readonly IMongoCollection<Category> _categories;
    public CategoryRepository(IMongoDatabase database)
    {
        _categories = database.GetCollection<Category>("Categories");
    }
    // Get every category in the collection
    public async Task<List<Category>> GetAllAsync()
    {
        return await _categories.Find(_ => true).ToListAsync();
    }
    // Find one category by its MongoDB ObjectId
    public async Task<Category?> GetByIdAsync(string id)
    {
        return await _categories.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    // Find one category by its URL slug (e.g. "mobile-phones")
    public async Task<Category?> GetBySlugAsync(string slug)
    {
        return await _categories.Find(x => x.Slug == slug).FirstOrDefaultAsync();
    }

    // Get all direct children of a parent category (pass null for root categories)
    public async Task<List<Category>> GetByParentIdAsync(string? parentId)
    {
        return await _categories.Find(x => x.ParentCategoryId == parentId).ToListAsync();
    }
    // Insert a new category document
    public async Task<Category> CreateAsync(Category category)
    {
        await _categories.InsertOneAsync(category);
        return category;
    }
    // Replace the entire document matching the given id
    public async Task<bool> UpdateAsync(string id, Category category)
    {
        category.Id = id;
        var result = await _categories.ReplaceOneAsync(x => x.Id == id, category);
        return result.ModifiedCount > 0;
    }
    // Hard-delete the document matching the given id
    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _categories.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

}