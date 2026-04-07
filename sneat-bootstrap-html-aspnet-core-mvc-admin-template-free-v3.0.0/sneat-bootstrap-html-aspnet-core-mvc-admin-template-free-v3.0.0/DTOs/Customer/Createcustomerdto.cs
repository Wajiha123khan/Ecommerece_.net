namespace AspnetCoreMvcFull.DTOs.Customer;

public class Createcustomerdto 
{
    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;}  = string.Empty;
    public string Email {get; set;}  = string.Empty;
    public string Password { get; set; } = string.Empty;   // Plain text — service hashes it before saving
    public string Phone {get; set;}  = string.Empty;
    public List<AddressDto> Addresses { get; set; } = new List<AddressDto>();

}