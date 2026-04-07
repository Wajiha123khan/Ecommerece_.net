using AspnetCoreMvcFull.DTOs.Product;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

[Route("Products")]  //All URLs start with /Products
public class ProductsController : Controller
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var products = await _service.GetAllAsync();
        return View(products);
    }

    [HttpGet("Create")]
    public IActionResult Create() => View();

    [HttpPost("Create")]         // ← was missing "Create"
    [ValidateAntiForgeryToken] // This is security protection
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto); // Service, please save this
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Details/{id}")]    // ← was missing entirely
    public async Task<IActionResult> Details(string id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpGet("Edit/{id}")]       // ← was missing entirely
    public async Task<IActionResult> Edit(string id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        ViewBag.ProductId = id;
        var dto = new UpdateProductDto
        {
            Name        = product.Name,
            Description = product.Description,
            Price       = product.Price,
            Stock       = product.Stock
        };
        return View(dto);
    }

    [HttpPost("Edit/{id}")]      // ← was missing "Edit/{id}"
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UpdateProductDto dto)
    {
        if (!ModelState.IsValid) { ViewBag.ProductId = id; return View(dto); }
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Delete/{id}")]     // ← was missing entirely
    public async Task<IActionResult> Delete(string id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost("Delete/{id}")]    // ← was missing "Delete/{id}"
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}