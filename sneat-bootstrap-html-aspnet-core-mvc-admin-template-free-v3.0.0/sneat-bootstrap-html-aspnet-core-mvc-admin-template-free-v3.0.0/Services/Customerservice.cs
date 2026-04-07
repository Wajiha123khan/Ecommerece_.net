using AspnetCoreMvcFull.DTOs.Customer;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using AspnetCoreMvcFull.Services.Interfaces;
using AutoMapper;

namespace AspnetCoreMvcFull.Services;

public class CustomerService : ICustomerService
{

    private readonly ICustomerRepository _repository; //// Database se baat karne ke liye
    private readonly IMapper _mapper; //// DTO ↔ Model conversion ke liye


    public CustomerService (ICustomerRepository repository, IMapper mapper) //// Constructor injection
    {
        _repository  = repository;
        _mapper = mapper; 
    }

// Saare customers fetch karo aur Response DTO mein convert karke return karo
    public async Task<List<CustomerResponseDto>> GetAllAsync() //// DB se List<Customer>
    {
        var customers = await _repository.GetAllAsync(); // ✅ fetch from DB
        return _mapper.Map<List<CustomerResponseDto>>(customers); //// List<Customer> → List<CustomerResponseDto>

    }

    // Ek customer fetch karo by Id — agar nahi mila to null
    public async Task<CustomerResponseDto?> GetByIdAsync(string id)
    {
        var customer = await _repository.GetByIdAsync(id);
        return customer is null ? null : _mapper.Map<CustomerResponseDto>(customer);
    }

    // Naya customer create karo
    // Business Logic: password ko plain text mein KABHI save nahi karte — BCrypt se hash kar

    public async Task<CustomerResponseDto> CreateAsync(Createcustomerdto dto)
    {
        // 1. DTO → Model
        var customer = _mapper.Map<Customer>(dto);

        // 2. Password hash karo (BCrypt.Net-Next NuGet package required)
        //    dto.Password = plain text (jaise "MySecret123")
        //    BCrypt.HashPassword = isko securely hash kar deta hai

        customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        // 3. Timestamps set karo
        customer.CreatedAt = DateTime.UtcNow;

        customer.IsActive = true;
        // 4. MongoDB mein save karo
        var created  = await _repository.CreateAsync(customer);
        // 5. Saved model ko Response DTO mein convert karke return karo
        return _mapper.Map<CustomerResponseDto>(created);

    }

    // Customer update karo by Id
    public async Task<bool> UpdateAsync(string id, UpdateCustomerDto dto)
    {

        // Pehle check karo — customer exist karta hai ya nahi

         var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false; // customer nahi mila → 404
        }

        // DTO ka data existing model mein copy karo (AutoMapper)
        // Note: PasswordHash yahan nahi badlega — UpdateCustomerDto mein password field nahi hai

         _mapper.Map(dto, existing);
 
        // MongoDB mein update karo
        return await _repository.UpdateAsync(id, existing);

        
    }

     // Customer delete karo by Id
    public async Task<bool> DeleteAsync(string id)
    {
        return await _repository.DeleteAsync(id);
    }


}