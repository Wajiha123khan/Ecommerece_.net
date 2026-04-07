using AspnetCoreMvcFull.DTOs.Coupon;
using AspnetCoreMvcFull.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

[Route("Coupons")]
public class CouponsController : Controller
{
    private readonly ICouponService _service;

    public CouponsController(ICouponService service)
    {
        _service = service;
    }

    // GET /Coupons
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var coupons = await _service.GetAllAsync();
        return View(coupons);
    }

    // GET /Coupons/Details/{id}
    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var coupon = await _service.GetByIdAsync(id);
        if (coupon is null) return NotFound();
        return View(coupon);
    }

    // GET /Coupons/Create
    [HttpGet("Create")]
    public IActionResult Create() => View();

    // POST /Coupons/Create
    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCouponDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET /Coupons/Edit/{id}
    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var coupon = await _service.GetByIdAsync(id);
        if (coupon is null) return NotFound();

        ViewBag.CouponId = id;

        var dto = new UpdateCouponDto
        {
            Code             = coupon.Code,
            DiscountType     = coupon.DiscountType,
            DiscountValue    = coupon.DiscountValue,
            MinOrderAmount   = coupon.MinOrderAmount,
            MaxDiscountAmount = coupon.MaxDiscountAmount,
            UsageLimit       = coupon.UsageLimit,
            ExpiryDate       = coupon.ExpiryDate,
            IsActive         = coupon.IsActive
        };

        return View(dto);
    }

    // POST /Coupons/Edit/{id}
    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UpdateCouponDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CouponId = id;
            return View(dto);
        }

        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();

        return RedirectToAction(nameof(Index));
    }

    // GET /Coupons/Delete/{id}
    [HttpGet("Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var coupon = await _service.GetByIdAsync(id);
        if (coupon is null) return NotFound();
        return View(coupon);
    }

    // POST /Coupons/Delete/{id}
    [HttpPost("Delete/{id}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}