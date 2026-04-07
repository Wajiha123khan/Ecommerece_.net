using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using MongoDB.Driver;

namespace AspnetCoreMvcFull.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _products; // mongosb database ke andar product collection hai 

    public ProductRepository(IMongoDatabase database) 
    {
        _products = database.GetCollection<Product>("Products");
    }

    public async Task<List<Product>> GetAllAsync()
    {
        //_ = koi bhi record
        //true = condition always true
        //_ = unused variable / discard parameter

        return await _products.Find(_ => true).ToListAsync(); //MongoDB collection mein documents search karo
    }

    public async Task<Product?> GetByIdAsync(string id)
    {
        //x = Product document
        //x.Id == id = jiska id match kare
        return await _products.Find(x => x.Id == id).FirstOrDefaultAsync(); //list me se pehla record le lo
    }

    public async Task<Product> CreateAsync(Product product)
    {
        await _products.InsertOneAsync(product); //MongoDB collection mein new document insert karo
        return product;
    }

    public async Task<bool> UpdateAsync(string id, Product product)
    {
        product.Id = id;
        var result = await _products.ReplaceOneAsync(x => x.Id == id, product); //jiska Id = id hai us document ko naye product se replace karo
        return result.ModifiedCount > 0; //agar 1 record update hua to true return karo
                                        // agar kuch update nahi hua to false
                                        //ModifiedCount = 1 → update success,ModifiedCount = 0 → update fail
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _products.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }
}