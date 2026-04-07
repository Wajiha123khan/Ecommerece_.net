namespace AspnetCoreMvcFull.DTOs.Order;

public class CreateOrderDto
{
    public string CustomerId {get; set;} = string.Empty;
    public List<OrderItemDto> Items { get; set; } =[];
    public string? CouponCode { get; set; }
    public AddressOrderDto ShippingAddress { get; set; } = new();
    public string? PaymentMethod { get; set; }

}

public class OrderItemDto
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class AddressOrderDto{
    public string Street  { get; set; } = string.Empty;
    public string City    { get; set; } = string.Empty;
    public string State   { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}