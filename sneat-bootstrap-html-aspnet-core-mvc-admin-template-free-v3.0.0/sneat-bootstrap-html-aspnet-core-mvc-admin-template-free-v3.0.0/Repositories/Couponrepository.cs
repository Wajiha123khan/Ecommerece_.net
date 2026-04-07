using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using MongoDB.Driver;
namespace AspnetCoreMvcFull.Repositories;

public class CouponRepository : ICouponRepository
{
     private readonly IMongoCollection<Coupon> _coupons;
 
    public CouponRepository(IMongoDatabase database)
    {
        _coupons = database.GetCollection<Coupon>("Coupons");
    }

    // Saare coupons MongoDB se fetch karo
    public async Task<List<Coupon>> GetAllAsync() => await _coupons.Find(_ => true).ToListAsync();

    // Ek coupon MongoDB se fetch karo
    public async Task<Coupon?> GetByIdAsync(string id) => await _coupons.Find(x => x.Id == id).FirstOrDefaultAsync();

     // Code se coupon dhundo (e.g. "SAVE10")
     public async Task<Coupon?> GetByCodeAsync(string code)
        => await _coupons.Find(x => x.Code == code).FirstOrDefaultAsync();
    
    // Naya coupon insert karo
    public async Task<Coupon> CreateAsync(Coupon coupon)
    {
        await _coupons.InsertOneAsync(coupon);
        return coupon;
    }

    // Existing coupon replace karo
     public async Task<bool> UpdateAsync(string id, Coupon coupon)
    {
        coupon.Id = id;
        var result = await _coupons.ReplaceOneAsync(x => x.Id == id, coupon);
        return result.ModifiedCount > 0;
    }

    //// Coupon delete karo
    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _coupons.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    // Jab coupon apply ho to UsedCount +1 karo (atomic increment)
    public async Task<bool> IncrementUsedCountAsync(string id)
    {
        var update = Builders<Coupon>.Update.Inc(x => x.UsedCount, 1);
        var result = await _coupons.UpdateOneAsync(x => x.Id == id, update);
        return result.ModifiedCount > 0;
    }

}