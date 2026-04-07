using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Repositories.Interfaces;
using MongoDB.Driver;

namespace AspnetCoreMvcFull.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _orders;
    public OrderRepository(IMongoDatabase database)
    {
        _orders = database.GetCollection<Order>("Orders");
    }

    public async Task<List<Order>> GetAllAsync() => await _orders.Find(_ => true ).ToListAsync();
    public async Task<Order?> GetByIdAsync(string id) => await _orders.Find(x => x.Id == id ).FirstOrDefaultAsync();
    public async Task<List<Order>> GetByCustomerIdAsync (string customerId) => await _orders.Find(x => x.CustomerId == customerId).ToListAsync();
    public async Task<List<Order>> GetByStatusAsync(OrderStatus status) => await _orders.Find(x => x.Status == status).ToListAsync();
    public async Task<Order> CreateAsync(Order order)
    {
        await _orders.InsertOneAsync(order);
        return order;
    }

    public async Task<bool> UpdateAsync(string id, Order order)
    {
        order.Id = id;
        var result = await _orders.ReplaceOneAsync(x => x.Id == id, order);
        return result.ModifiedCount > 0;
    }
    public async Task<bool> DeleteAsync (string id)
    {
        var result = await _orders.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }
}