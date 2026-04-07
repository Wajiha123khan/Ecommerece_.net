using AspnetCoreMvcFull.DTOs.Order; //Contains Data Transfer Objects (DTOs) for orders. DTOs are simplified objects used to send/receive data without exposing the full database mode
using AspnetCoreMvcFull.Models; // Contains the core entity classes (database representations), e.g., Order, OrderItem.
using AspnetCoreMvcFull.Repositories.Interfaces; // Interface for the repository (IOrderRepository) that handles database operations.
using AspnetCoreMvcFull.Services.Interfaces; // Interface for the service (IOrderService) that handles business logic. GetAllAsync, CreateAsync.
using AutoMapper; //Library for mapping objects automatically (e.g., mapping Order → OrderResponseDto).

namespace AspnetCoreMvcFull.Services;


public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository; //Handles database operations like get, create, update, delete orders.
    private readonly IMapper _mapper;

    public OrderService(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }
     
    public async Task<List<OrderResponseDto>> GetAllAsync() // Task => it about future async and await so it can be later to return the list like a collection of order item
    {
        var orders = await _repository.GetAllAsync(); //Calls the repository to fetch all orders from the database asynchronously.
        return _mapper.Map<List<OrderResponseDto>> (orders); //Converts the Order entities to DTOs to send to the client.
    }

    public async Task<OrderResponseDto?> GetByIdAsync(string id) //in this ? indeicate so it if exist so it retun or it doesnot exist so it could be null //Gets an order by its ID.
    {
        var order = await _repository.GetByIdAsync(id); //Calls the repository to fetch the order by its ID asynchronously.
        return order is null ? null :  _mapper.Map<OrderResponseDto> (order); //Converts the Order entity to a DTO to send to the client.
    }

    public async Task<List<OrderResponseDto>> GetByCustomerIdAsync(string customerId) //Gets all orders by a customer's ID.
    {
        var orders = await _repository.GetByCustomerIdAsync(customerId); // Repository filters by customerId. Integration: Useful in controllers like /api/orders/customer/{customerId}
        return _mapper.Map<List<OrderResponseDto>>(orders); //Converts the Order entities to DTOs to send to the client.
    }

    public async Task<List<OrderResponseDto>> GetByStatusAsync(OrderStatus status) //Fetches orders filtered by status (Pending, Completed, etc.).
    {
        var orders = await _repository.GetByStatusAsync(status); // Repository filters by status. Integration: Useful in controllers like /api/orders/status/{status}
        return _mapper.Map<List<OrderResponseDto>>(orders); //Converts the Order entities to DTOs to send to the client.
    }

    public async Task<OrderResponseDto> CreateAsync(CreateOrderDto dto) //Creates a new order.
    {
        var order = _mapper.Map<Order>(dto); // Converts incoming DTO to database entity.
        // calculate total from items
        order.SubTotal = order.Items.Sum(i => i.UnitPrice * i.Quantity); // Calculates total price of all items before discounts.
        foreach (var item in order.Items) // Calculates total price of each item.
            item.Total = item.UnitPrice * item.Quantity; // Calculates total price of each item.
        order.Discount  = 0; // coupon logic: extend here Placeholder for coupons/discount logic.
        order.Total     = order.SubTotal - order.Discount; // Calculates total price of the order after discounts.
        order.Status    = OrderStatus.Pending; // Sets the order status to pending.
        order.OrderDate = DateTime.UtcNow; // Sets the order date to the current date and time.
        order.CreatedAt = DateTime.UtcNow; // Sets the created at date and time.
        order.UpdatedAt = DateTime.UtcNow; // Sets the updated at date and time.
    var created = await _repository.CreateAsync(order); // Calls the repository to create the order in the database asynchronously.
    return _mapper.Map<OrderResponseDto>(created); // Converts the created Order entity to a DTO to send to the client.
    }


    public async Task<bool> UpdateAsync(string id, UpdateOrderDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        _mapper.Map(dto, existing);
        existing.UpdatedAt = DateTime.UtcNow;

        return await _repository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteAsync(string id)
        => await _repository.DeleteAsync(id);

}