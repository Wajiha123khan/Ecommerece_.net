using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.Repositories.Interfaces;
 
// IRepository<Customer> se sab basic CRUD methods inherit ho jaate hain
// Yahan sirf Customer-specific extra methods add karo (agar chahiye)

public interface ICustomerRepository : IRepository<Customer>
{
     // Email se customer dhundhna — login ya duplicate check ke liye useful
    Task<Customer?> GetByEmailAsync(string email);
}