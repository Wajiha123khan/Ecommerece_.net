using AspnetCoreMvcFull.Models;
using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.DTOs.Coupon;

public class UpdateCouponDto
{
    [Required]
    public string Code { get; set; } = string.Empty;

    public DiscountType DiscountType { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal DiscountValue { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MinOrderAmount { get; set; }

    public decimal? MaxDiscountAmount { get; set; }

    [Range(1, int.MaxValue)]
    public int UsageLimit { get; set; }

    public DateTime ExpiryDate { get; set; }

    public bool IsActive { get; set; }
}