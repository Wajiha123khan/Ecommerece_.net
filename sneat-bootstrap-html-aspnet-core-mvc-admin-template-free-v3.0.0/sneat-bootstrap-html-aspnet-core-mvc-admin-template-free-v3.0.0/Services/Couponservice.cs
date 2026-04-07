using AspnetCoreMvcFull.DTOs.Coupon;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using AspnetCoreMvcFull.Services.Interfaces;
using AutoMapper;
 
namespace AspnetCoreMvcFull.Services;
 
public class CouponService : ICouponService
{

    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

      public CouponService(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // Saare coupons fetch karo aur DTO mein convert karo
    public async Task<List<CouponResponseDto>> GetAllAsync()
    {
        var coupons = await _repository.GetAllAsync();
        return _mapper.Map<List<CouponResponseDto>>(coupons);
    }

    // Id se ek coupon lo

    public async Task<CouponResponseDto?> GetByIdAsync(string id)
    {
        var coupon = await _repository.GetByIdAsync(id);
        return coupon is null ? null : _mapper.Map<CouponResponseDto>(coupon);
    }

    // Code se coupon lo (e.g. user ne "SAVE10" enter kiya)
    public async Task<CouponResponseDto?> GetByCodeAsync(string code)
    {
        var coupon = await _repository.GetByCodeAsync(code);
        return coupon is null ? null : _mapper.Map<CouponResponseDto>(coupon);
    }

    // Naya coupon banao
    public async Task<CouponResponseDto> CreateAsync(CreateCouponDto dto)
    {
        var coupon = _mapper.Map<Coupon>(dto);
        coupon.UsedCount = 0;
        coupon.CreatedAt = DateTime.UtcNow;
        coupon.UpdatedAt = DateTime.UtcNow;
 
        var created = await _repository.CreateAsync(coupon);
        return _mapper.Map<CouponResponseDto>(created);
    }

    // Existing coupon update karo

    public async Task<bool> UpdateAsync(string id, UpdateCouponDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;
 
        _mapper.Map(dto, existing);         // DTO se data copy karo existing model mein
        existing.UpdatedAt = DateTime.UtcNow;
 
        return await _repository.UpdateAsync(id, existing);
    }

    // Coupon delete karo

    public async Task<bool> DeleteAsync(string id)
        => await _repository.DeleteAsync(id);

    // Coupon validate karo before applying on order
    public async Task<CouponResponseDto?> ValidateAsync(string code, decimal orderTotal)
    {
         var coupon = await _repository.GetByCodeAsync(code);
         if (coupon is null) return null; //// coupon exist nahi karta
         if (!coupon.IsActive) return null; // coupon inactive karta
         if (coupon.ExpiryDate < DateTime.UtcNow) return null; // coupon expired karta
         if (coupon.UsedCount >= coupon.UsageLimit) return null; // coupon usage limit exceeded karta
         if (orderTotal < coupon.MinOrderAmount) return null; //// order amount kam hai minimum se
         return _mapper.Map<CouponResponseDto>(coupon);
    }
}