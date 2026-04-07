using AspnetCoreMvcFull.DTOs.Product;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using AspnetCoreMvcFull.Services.Interfaces;
using AutoMapper;

namespace AspnetCoreMvcFull.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository; // database se baat krne ke lye hoti hai
    private readonly IMapper _mapper; // dto ko model amin cinvert krne ke liye

    public ProductService(IProductRepository repository, IMapper mapper) // Constructor injection
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync(); // respository se data lo // mean database se which is List<Product>
        return _mapper.Map<List<ProductResponseDto>>(products); // Model ko DTO mein convert karo , List<Product> → List<ProductResponseDto>
    }

    public async Task<ProductResponseDto?> GetByIdAsync(string id)
    {
        var product = await _repository.GetByIdAsync(id); 
        return product is null ? null : _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto) // DTO ko model mein convert kar rahe hain. // CreateProductDto → Product

    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;

        var created = await _repository.CreateAsync(product); //Repository ko save karne bolo,Repository MongoDB mein insert karega.
        return _mapper.Map<ProductResponseDto>(created);
    }

    public async Task<bool> UpdateAsync(string id, UpdateProductDto dto)
    {
        var existing = await _repository.GetByIdAsync(id); //   product exist karta hai ya nahi.
        if (existing is null)
        {
            return false;
        }

        _mapper.Map(dto, existing); // DTO se data copy karo    
        existing.UpdatedAt = DateTime.UtcNow;   

        return await _repository.UpdateAsync(id, existing); //Repository MongoDB mein replace/update karega
    }

    public async Task<bool> DeleteAsync(string id)
    {
        return await _repository.DeleteAsync(id);
    }
}