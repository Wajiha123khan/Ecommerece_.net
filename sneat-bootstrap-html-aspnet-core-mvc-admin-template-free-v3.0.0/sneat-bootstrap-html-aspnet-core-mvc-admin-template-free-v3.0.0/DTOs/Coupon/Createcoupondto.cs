using AspnetCoreMvcFull.Models;
using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.DTOs.Coupon;
public class CreateCouponDto
{

    [Required]
    public string Code { get; set; } = string.Empty;
 
    public DiscountType DiscountType { get; set; }
 
    [Range(0.01, double.MaxValue)] //this is to ensure the discount value is greater than 0.01
    public decimal DiscountValue { get; set; }
 
    [Range(0, double.MaxValue)] //this is to ensure the minimum order amount is greater than 0
    public decimal MinOrderAmount { get; set; }
 
    public decimal? MaxDiscountAmount { get; set; } //this is to ensure the maximum discount amount is greater than 0
 
    [Range(1, int.MaxValue)] //this is to ensure the usage limit is greater than 1
    public int UsageLimit { get; set; }
 
    public DateTime ExpiryDate { get; set; }
 
    public bool IsActive { get; set; } = true;
}