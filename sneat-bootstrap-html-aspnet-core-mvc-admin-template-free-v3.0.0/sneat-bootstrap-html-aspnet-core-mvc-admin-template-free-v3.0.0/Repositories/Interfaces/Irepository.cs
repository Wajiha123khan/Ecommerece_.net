namespace AspnetCoreMvcFull.Repositories.Interfaces;

// Generic interface — har model ke liye reuse ho sakta hai (T = koi bhi model class)
// Jaise IRepository<Product>, IRepository<Customer> etc.

public interface IRepository<T>
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(string id);
    Task<T> CreateAsync(T entity);
    Task<bool> UpdateAsync(string id, T entity);
    Task<bool> DeleteAsync(string id);


}