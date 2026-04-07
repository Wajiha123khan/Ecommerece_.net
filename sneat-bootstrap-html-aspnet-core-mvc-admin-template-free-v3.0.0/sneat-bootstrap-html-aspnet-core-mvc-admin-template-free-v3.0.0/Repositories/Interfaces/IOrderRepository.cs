using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order?>      GetByIdAsync(string id);
    Task<List<Order>> GetByCustomerIdAsync(string customerId);
    Task<List<Order>> GetByStatusAsync(OrderStatus status);
    Task<Order>       CreateAsync(Order order);
    Task<bool>        UpdateAsync(string id, Order order);
    Task<bool>        DeleteAsync(string id);
}