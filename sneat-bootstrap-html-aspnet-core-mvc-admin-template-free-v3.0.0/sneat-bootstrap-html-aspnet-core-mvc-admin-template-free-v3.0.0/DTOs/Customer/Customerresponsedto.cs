namespace AspnetCoreMvcFull.DTOs.Customer;

public class CustomerResponseDto
{
    public string? Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
   public List<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // PasswordHash yahan NAHI hai — security ke liye kabhi expose nahi karte
}