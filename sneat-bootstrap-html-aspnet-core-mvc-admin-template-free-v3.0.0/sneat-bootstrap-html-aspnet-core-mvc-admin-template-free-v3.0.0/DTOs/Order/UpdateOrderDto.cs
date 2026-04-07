namespace AspnetCoreMvcFull.DTOs.Order;
using AspnetCoreMvcFull.Models;
public class UpdateOrderDto 
{
    public OrderStatus Status       { get; set; }
    public AddressOrderDto  ShippingAddress { get; set; } = new();
    public DateTime?   DeliveredAt  { get; set; }
}