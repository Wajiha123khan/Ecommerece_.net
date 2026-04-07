using AspnetCoreMvcFull.Models;
namespace AspnetCoreMvcFull.DTOs.Order;

public class OrderResponseDto 
{
    public string? Id {get; set;}
    public string CustomerId     { get; set; } = string.Empty;
    public List<OrderItem> Items     { get; set; } = [];
    public decimal SubTotal       { get; set; }
    public decimal Discount       { get; set; }
    public decimal Total          { get; set; }
    public string?    CouponCode     { get; set; }
    public OrderStatus Status        { get; set; }
    public Address    ShippingAddress{ get; set; } = new();
    public string?    PaymentMethod  { get; set; }
    public DateTime   OrderDate      { get; set; }
    public DateTime?  DeliveredAt    { get; set; }

}