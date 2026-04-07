using AspnetCoreMvcFull.DTOs.Customer;

namespace AspnetCoreMvcFull.Services.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerResponseDto>> GetAllAsync();
    Task<CustomerResponseDto?> GetByIdAsync(string id);
    Task<CustomerResponseDto> CreateAsync(Createcustomerdto dto);
    Task<bool> UpdateAsync(string id, UpdateCustomerDto dto);
    Task<bool> DeleteAsync(string id);
}