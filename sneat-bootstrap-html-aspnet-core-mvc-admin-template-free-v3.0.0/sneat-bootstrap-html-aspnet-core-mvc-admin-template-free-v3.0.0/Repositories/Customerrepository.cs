using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using MongoDB.Driver;

namespace AspnetCoreMvcFull.Repositories;

public class CustomerRepository : ICustomerRepository 
{
    private readonly IMongoCollection<Customer> _customers; // MongoDB ke andar "Customers" collection

    public CustomerRepository(IMongoDatabase database)
    {
        _customers = database.GetCollection<Customer> ("Customers");

    }

    // Saare customers la ao — koi filter nahi (_ => true = sab records)
    public async Task<List<Customer>> GetAllAsync ()
    {
        return await _customers.Find(_ => true).ToListAsync();
    }

    // Id se ek customer dhundho — agar nahi mila to null return hoga

    public async Task<Customer?> GetByIdAsync (string id)
    {
        return await _customers.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    // Email se customer dhundho — duplicate email check ya login ke liye
    public async Task<Customer?> GetByEmailAsync (string email)
    {
        return await _customers.Find(x => x.Email == email).FirstOrDefaultAsync();
    }

    // Naya customer MongoDB mein insert karo
    public async Task<Customer> CreateAsync (Customer customer)
    {
        await _customers.InsertOneAsync(customer);
        return customer; // MongoDB InsertOneAsync ke baad Id auto-set ho jaata hai
        
    }

    // Existing customer ko naye data se replace karo
    public async Task<bool> UpdateAsync (string id, Customer customer)
    {
        customer.Id = id; // make sure Id same rahe
         var result = await _customers.ReplaceOneAsync(x => x.Id == id, customer);
        return result.ModifiedCount > 0;
        
    }

    // Id se customer delete karo
    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _customers.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0; // true = delete hua
    }


}



