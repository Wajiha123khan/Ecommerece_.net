using AspnetCoreMvcFull.DTOs.Product;

namespace AspnetCoreMvcFull.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(string id);
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    Task<bool> UpdateAsync(string id, UpdateProductDto dto);
    Task<bool> DeleteAsync(string id);
}