using AspnetCoreMvcFull.DTOs.Order;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers.Api;
[ApiController]
[Route("api/orders")]

public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service) => _service =service;

    [HttpGet]
    public async Task <ActionResult<List<OrderResponseDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponseDto>> GetById(string id)
    {
        var order = await _service.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetByCustomer(string customerId)
        => Ok(await _service.GetByCustomerIdAsync(customerId));

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetByStatus(OrderStatus status)
        => Ok(await _service.GetByStatusAsync(status));

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> Create([FromBody] CreateOrderDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateOrderDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}