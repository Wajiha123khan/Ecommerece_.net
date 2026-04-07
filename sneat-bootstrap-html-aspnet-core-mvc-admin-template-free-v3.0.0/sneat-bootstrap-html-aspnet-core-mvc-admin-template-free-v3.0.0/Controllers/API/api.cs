using AspnetCoreMvcFull.DTOs.Product;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers.Api;

// asp.net data can from diff places 

// URL  ->  FromRoute 
// Query -> FromQuery
//Body[Json] -> FromBody

//[ApiController]  -> Prameter type : Simple(string, id) come from URL/Query , Prameter type : Complex(class/dto) comes from Body(json)
// public IActionResult Create(CreateProductDto dto)

//Why it works WITHOUT [FromBody]?
//Because:
// DTO = complex type → automatically from BODY

//So internally it behaves like:
//Create([FromBody] CreateProductDto dto)

//THEN WHY WRITE [FromBody]?
// 1) Clarity -> Create([FromBody] dto) = "This is coming from JSON"
// 2) Safety (future-proof) -> If [ApiController] is removed later → code still works
// 3) Professional code style 


//////////
/// Simple Types -> string,int,bool = These usually come from: URL or Query
/// Complex Typ ->  Classes / DTOs = CreateProductDto dto, UpdateProductDto dto = BODY (JSON)
/// CREATE = public IActionResult Create(CreateProductDto dto) = POST /api/products -> dto , compelx , BODY
/// GET BY ID = public IActionResult GetById(string id) = GET /api/products/123 -> id,Simple,URL
/// UPDATE = public IActionResult Update(string id, UpdateProductDto dto) = PUT /api/products/123 -> id,Simple,URL and dto,complex,body
/// DELETE = public IActionResult Delete(string id) = id, simple, url
/// 


[ApiController] //This is a special helper for APIs like Model validation auto-check, Automatic binding (body, query, etc.)
[Route("api/products")]
public class ProductsController : ControllerBase // This controller ONLY sends data (JSON), not UI
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAll()
    {
        var products = await _service.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(string id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> Create([FromBody] CreateProductDto dto) //Take data from request BODY (JSON)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateProductDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}