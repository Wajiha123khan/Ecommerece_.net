using AspnetCoreMvcFull.DTOs.Customer;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

[Route("Customers")]  // All URLs start with /Customers
public class CustomersController : Controller  // Controller = MVC, supports View(), ViewBag, RedirectToAction
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    // GET /Customers
    // Saare customers fetch karo aur list view mein dikhao
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var customers = await _service.GetAllAsync();
        return View(customers); // Views/Customers/Index.cshtml
    }

    // GET /Customers/Create
    // Empty create form dikhao
    [HttpGet("Create")]
    public IActionResult Create() => View(); // Views/Customers/Create.cshtml

    // POST /Customers/Create
    // Form submit hone par naya customer save karo
    [HttpPost("Create")]
    [ValidateAntiForgeryToken] // This is security protection (CSRF attacks se bachao)
    public async Task<IActionResult> Create(Createcustomerdto dto)
    {
        if (!ModelState.IsValid) return View(dto); // Validation fail — form errors ke saath dobara dikhao
        await _service.CreateAsync(dto);           // Service, please save this
        return RedirectToAction(nameof(Index));    // Success — list pe wapas jao
    }

    // GET /Customers/Details/{id}
    // Ek customer ki full details dikhao
    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null) return NotFound();
        return View(customer); // Views/Customers/Details.cshtml
    }

    // GET /Customers/Edit/{id}
    // Edit form dikhao — existing data pre-fill karke
    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null) return NotFound();
        ViewBag.CustomerId = id; // View mein Id chahiye hoga form action ke liye
        var dto = new UpdateCustomerDto
        {
            FirstName = customer.FirstName,
            LastName  = customer.LastName,
            Email     = customer.Email,
            Phone     = customer.Phone,
            Addresses = customer.Addresses,
            IsActive  = customer.IsActive
        };
        return View(dto); // Views/Customers/Edit.cshtml
    }

    // POST /Customers/Edit/{id}
    // Edit form submit — customer update karo
    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UpdateCustomerDto dto)
    {
        if (!ModelState.IsValid) { ViewBag.CustomerId = id; return View(dto); }
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return RedirectToAction(nameof(Index)); // Success — list pe wapas jao
    }

    // GET /Customers/Delete/{id}
    // Delete confirmation page dikhao
    [HttpGet("Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null) return NotFound();
        return View(customer); // Views/Customers/Delete.cshtml
    }

    // POST /Customers/Delete/{id}
    // Confirmation ke baad customer actually delete karo
    [HttpPost("Delete/{id}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index)); // Delete ke baad list pe wapas
    }
}