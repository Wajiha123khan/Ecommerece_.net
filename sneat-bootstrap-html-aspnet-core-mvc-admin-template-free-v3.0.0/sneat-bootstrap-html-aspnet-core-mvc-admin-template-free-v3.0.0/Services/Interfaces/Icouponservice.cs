using AspnetCoreMvcFull.DTOs.Coupon;
 
namespace AspnetCoreMvcFull.Services.Interfaces;
 
public interface ICouponService
{

    Task<List<CouponResponseDto>> GetAllAsync();
    Task<CouponResponseDto?> GetByIdAsync(string id);
    Task<CouponResponseDto?> GetByCodeAsync(string code);
    Task<CouponResponseDto> CreateAsync(CreateCouponDto dto);
    Task<bool> UpdateAsync(string id, UpdateCouponDto dto);
    Task<bool> DeleteAsync(string id);

    // <summary>
    /// Validates a coupon code against the order total.
    /// Returns the coupon if valid, null if invalid/expired/over-limit.
    /// </summary>
    Task<CouponResponseDto?> ValidateAsync(string code, decimal orderTotal);
}