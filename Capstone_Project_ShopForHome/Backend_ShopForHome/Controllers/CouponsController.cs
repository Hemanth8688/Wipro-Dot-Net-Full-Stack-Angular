using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly AppDbContext _db;
    public CouponsController(AppDbContext db) => _db = db;

    // Get all coupons (Admin only)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var coupons = await _db.Coupons.ToListAsync();
        return Ok(coupons);
    }

    // Get logged-in user's coupons
    [HttpGet("my")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> GetMyCoupons()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized();

        var coupons = await _db.UserCoupons
            .Where(uc => uc.UserId == userId.Value)
            .Include(uc => uc.Coupon)
            .Select(uc => uc.Coupon)
            .ToListAsync();

        return Ok(coupons);
    }

    // Admin: create & assign
    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateCouponDto dto)
    {
        var coupon = new Coupon
        {
            Code = dto.Code,
            DiscountPercent = dto.DiscountPercent,
            ExpiresAt = dto.ExpiresAt,
            IsActive = dto.IsActive
        };

        _db.Coupons.Add(coupon);
        await _db.SaveChangesAsync();
        return Ok(coupon);
    }

    // Assign coupon to a specific user
    [HttpPost("assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Assign([FromQuery] int userId, [FromQuery] int couponId)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound(new { error = "User not found" });
        if (!await _db.Coupons.AnyAsync(c => c.Id == couponId)) return NotFound(new { error = "Coupon not found" });
        var existing = await _db.UserCoupons
    .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CouponId == couponId);

    if (existing != null)
    {
        return BadRequest("User already has this coupon assigned.");
    }

        _db.UserCoupons.Add(new UserCoupon { UserId = userId, CouponId = couponId });
        await _db.SaveChangesAsync();
        return Ok(new { message = "Coupon assigned." });
    }
}
