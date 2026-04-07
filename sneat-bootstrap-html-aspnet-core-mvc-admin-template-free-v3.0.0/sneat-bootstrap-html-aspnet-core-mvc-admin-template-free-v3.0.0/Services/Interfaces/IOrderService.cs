using AspnetCoreMvcFull.DTOs.Order;
using AspnetCoreMvcFull.Models;
namespace AspnetCoreMvcFull.Services.Interfaces;

public interface IOrderService
{
    Task<List<OrderResponseDto>> GetAllAsync();
    Task<OrderResponseDto?> GetByIdAsync(string id);
    Task<List<OrderResponseDto>> GetByCustomerIdAsync(string customerId);
    Task<List<OrderResponseDto>> GetByStatusAsync(OrderStatus status);
    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);
    Task<bool>  UpdateAsync(string id, UpdateOrderDto dto);
    Task<bool>  DeleteAsync(string id);

}