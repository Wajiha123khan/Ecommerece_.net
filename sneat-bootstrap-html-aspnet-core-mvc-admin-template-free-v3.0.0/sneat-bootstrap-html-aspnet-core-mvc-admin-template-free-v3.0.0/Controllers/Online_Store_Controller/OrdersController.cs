using AspnetCoreMvcFull.DTOs.Order;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

[Route("Orders")]
public class OrdersController : Controller
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service) => _service = service;

    [HttpGet("")]
    public async Task<IActionResult> Index()
        => View(await _service.GetAllAsync());

    [HttpGet("Create")]
    public IActionResult Create() => View();

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var order = await _service.GetByIdAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var order = await _service.GetByIdAsync(id);
        if (order is null) return NotFound();
        ViewBag.OrderId = id;
        var dto = new UpdateOrderDto
        {
            Status          = order.Status,
            ShippingAddress = new AddressOrderDto
            {
                Street  = order.ShippingAddress.Street,
                City    = order.ShippingAddress.City,
                State   = order.ShippingAddress.State,
                ZipCode = order.ShippingAddress.ZipCode,
                Country = order.ShippingAddress.Country
            }
        };
        return View(dto);
    }

    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UpdateOrderDto dto)
    {
        if (!ModelState.IsValid) { ViewBag.OrderId = id; return View(dto); }
        var updated = await _service.UpdateAsync(id, dto);
        return updated ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpGet("Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var order = await _service.GetByIdAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost("Delete/{id}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}