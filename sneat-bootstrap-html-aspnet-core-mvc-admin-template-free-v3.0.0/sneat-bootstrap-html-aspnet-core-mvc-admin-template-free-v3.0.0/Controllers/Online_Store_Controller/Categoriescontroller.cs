using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcFull.DTOs.Category;
using AspnetCoreMvcFull.Services.Interfaces;
 
namespace AspnetCoreMvcFull.Controllers;
 
[Route("Categories")]
public class CategoriesController : Controller
{
     private readonly ICategoryService _service;
     public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    // GET /Categories
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var categories = await _service.GetAllAsync();
        return View(categories);
    }

    // GET /Categories/Create
    [HttpGet("Create")]
    public IActionResult Create() => View();

     // POST /Categories/Create
    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET /Categories/Details/{id}
    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    // GET /Categories/Edit/{id}
    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null) return NotFound();
 
        ViewBag.CategoryId = id;
        var dto = new UpdateCategoryDto
        {
            Name              = category.Name,
            Slug              = category.Slug,
            Description       = category.Description,
            ParentCategoryId  = category.ParentCategoryId,
            ImageUrl          = category.ImageUrl,
            IsActive          = category.IsActive
        };
        return View(dto);
    }

    // POST /Categories/Edit/{id}
    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid) { ViewBag.CategoryId = id; return View(dto); }
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return RedirectToAction(nameof(Index));
    }
 
    // GET /Categories/Delete/{id}
    [HttpGet("Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    // POST /Categories/Delete/{id}
    [HttpPost("Delete/{id}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

}