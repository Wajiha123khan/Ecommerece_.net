using AspnetCoreMvcFull.DTOs.Customer;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers.Api;

// Data can come from different places in ASP.NET:

// URL   -> FromRoute   (e.g. /api/customers/123  → string id)
// Query -> FromQuery   (e.g. /api/customers?page=1 → int page)
// Body  -> FromBody    (e.g. JSON payload → CreateCustomerDto dto)

// [ApiController] -> Parameter type rules:
//   Simple types  (string, int, bool)  → come from URL / Query automatically
//   Complex types (class / DTO)        → come from Body (JSON) automatically

// So this works WITHOUT [FromBody]:
//   public IActionResult Create(CreateCustomerDto dto)
// Because: DTO = complex type → automatically bound from BODY

// Then WHY write [FromBody] explicitly?
//   1) Clarity     → Create([FromBody] dto) = "This is coming from JSON body"
//   2) Safety      → If [ApiController] is removed later, code still works
//   3) Professional code style

//////////
// Simple Types  → string, int, bool           → come from: URL or Query
// Complex Types → Classes / DTOs              → come from: Body (JSON)
//
// GET ALL    → GetAll()                        → no param
// GET BY ID  → GetById(string id)             → id, simple, URL
// CREATE     → Create(CreateCustomerDto dto)  → dto, complex, BODY
// UPDATE     → Update(string id, UpdateCustomerDto dto) → id=URL, dto=BODY
// DELETE     → Delete(string id)              → id, simple, URL

[ApiController] // Special helper for APIs: auto model validation, auto binding (body/query/route)
[Route("api/customers")]
public class CustomersController : ControllerBase // ControllerBase = ONLY sends data (JSON), no View() support
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    // GET /api/customers
    [HttpGet]
    public async Task<ActionResult<List<CustomerResponseDto>>> GetAll()
    {
        var customers = await _service.GetAllAsync();
        return Ok(customers); // 200 OK
    }

    // GET /api/customers/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerResponseDto>> GetById(string id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null) return NotFound(); // 404 Not Found
        return Ok(customer);                     // 200 OK
    }

    // POST /api/customers
    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create([FromBody] Createcustomerdto dto) // Take data from request BODY (JSON)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created); // 201 Created
    }

    // PUT /api/customers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCustomerDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound(); // 404 Not Found
        return NoContent();             // 204 No Content
    }

    // DELETE /api/customers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound(); // 404 Not Found
        return NoContent();             // 204 No Content
    }
}