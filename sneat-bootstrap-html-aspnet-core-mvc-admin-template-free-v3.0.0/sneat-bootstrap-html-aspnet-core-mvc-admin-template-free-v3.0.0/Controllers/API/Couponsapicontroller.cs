using AspnetCoreMvcFull.DTOs.Coupon;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
 
namespace AspnetCoreMvcFull.Controllers.Api;

[ApiController]
[Route("api/coupons")]
public class CouponsApiController : ControllerBase
{

    private readonly ICouponService _service;
 
    public CouponsApiController(ICouponService service)
    {
        _service = service;
    }

    // GET api/coupons
    [HttpGet]
    public async Task<ActionResult<List<CouponResponseDto>>> GetAll()
    {
        var coupons = await _service.GetAllAsync();
        return Ok(coupons);
    }

    // GET api/coupons/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CouponResponseDto>> GetById(string id)
    {
        var coupon = await _service.GetByIdAsync(id);
        if (coupon is null) return NotFound();
        return Ok(coupon);
    }

    // GET api/coupons/code/{code}
    [HttpGet("code/{code}")]
    public async Task<ActionResult<CouponResponseDto>> GetByCode(string code)
    {
        var coupon = await _service.GetByCodeAsync(code);
        if (coupon is null) return NotFound();
        return Ok(coupon);
    }

    // POST api/coupons
    [HttpPost]
    public async Task<ActionResult<CouponResponseDto>> Create([FromBody] CreateCouponDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/coupons/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCouponDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }


    // DELETE api/coupons/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // POST api/coupons/validate
    // Body: { "code": "SAVE10", "orderTotal": 500 }
    [HttpPost("validate")]
    public async Task<ActionResult<CouponResponseDto>> Validate([FromBody] ValidateCouponDto dto)
    {
        var coupon = await _service.ValidateAsync(dto.Code, dto.OrderTotal);
        if (coupon is null) return BadRequest(new { message = "Coupon is invalid, expired, or not applicable." });
        return Ok(coupon);
    }



}
// Small inline DTO just for validate endpoint
public record ValidateCouponDto(string Code, decimal OrderTotal);