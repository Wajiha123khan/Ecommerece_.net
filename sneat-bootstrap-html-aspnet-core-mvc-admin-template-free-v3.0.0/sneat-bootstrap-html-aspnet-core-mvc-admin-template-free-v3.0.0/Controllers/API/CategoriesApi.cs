using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcFull.DTOs.Category;
using AspnetCoreMvcFull.Services.Interfaces;

namespace AspnetCoreMvcFull.Controllers.Api;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    // GET api/categories
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponseDto>>> GetAll()
    {
        var categories = await _service.GetAllAsync();
        return Ok(categories);
    }

    // GET api/categories/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseDto>> GetById(string id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null) return NotFound();
        return Ok(category);
    }

    // GET api/categories/slug/{slug}  →  e.g. /api/categories/slug/mobile-phones
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<CategoryResponseDto>> GetBySlug(string slug)
    {
        var category = await _service.GetBySlugAsync(slug);
        if (category is null) return NotFound();
        return Ok(category);
    }

    // GET api/categories/{parentId}/children  →  subcategories of a parent
    // GET api/categories/roots               →  top-level categories (no parent)
    [HttpGet("{parentId}/children")]
    public async Task<ActionResult<List<CategoryResponseDto>>> GetChildren(string parentId)
    {
        var children = await _service.GetByParentIdAsync(parentId);
        return Ok(children);
    }

    [HttpGet("roots")]
    public async Task<ActionResult<List<CategoryResponseDto>>> GetRoots()
    {
        // parentId = null means root category
        var roots = await _service.GetByParentIdAsync(null);
        return Ok(roots);
    }

    // POST api/categories
    [HttpPost]
    public async Task<ActionResult<CategoryResponseDto>> Create([FromBody] CreateCategoryDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/categories/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCategoryDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // DELETE api/categories/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}