namespace AspnetCoreMvcFull.DTOs.Customer;
public class UpdateCustomerDto
{
    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;}  = string.Empty;
    public string Email {get; set;}  = string.Empty;
    public string Phone {get; set;}  = string.Empty;
    public List<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    public bool IsActive {get; set;}
}