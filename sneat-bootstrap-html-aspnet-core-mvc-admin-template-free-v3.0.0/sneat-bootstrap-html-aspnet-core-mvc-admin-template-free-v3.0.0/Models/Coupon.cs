using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AspnetCoreMvcFull.Models;
public enum DiscountType { Percentage, Fixed }

public class Coupon
{

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Code { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.String)]
    public DiscountType DiscountType { get; set; } /// Percentage / Fixed
    public decimal DiscountValue { get; set; }
    public decimal MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}