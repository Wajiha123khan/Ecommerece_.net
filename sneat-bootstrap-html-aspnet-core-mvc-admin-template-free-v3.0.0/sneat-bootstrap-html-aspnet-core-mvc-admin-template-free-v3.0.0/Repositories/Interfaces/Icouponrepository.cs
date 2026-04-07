using AspnetCoreMvcFull.Models;
namespace AspnetCoreMvcFull.Repositories.Interfaces;

public interface ICouponRepository
{

    Task<List<Coupon>> GetAllAsync();
    Task<Coupon?> GetByIdAsync(string id);
    Task<Coupon?> GetByCodeAsync(string code);
    Task<Coupon> CreateAsync(Coupon coupon);
    Task<bool> UpdateAsync(string id, Coupon coupon);
    Task<bool> DeleteAsync(string id);
    Task<bool> IncrementUsedCountAsync(string id);
    
}