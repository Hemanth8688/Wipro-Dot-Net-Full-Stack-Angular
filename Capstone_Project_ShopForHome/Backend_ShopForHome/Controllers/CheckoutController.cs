using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CheckoutController : ControllerBase
{
    private readonly AppDbContext _db;
    public CheckoutController(AppDbContext db) => _db = db;

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutRequest req)
    {
        var uid = UserId();
        var cart = await _db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == uid);

        if (cart == null || !cart.Items.Any())
            return BadRequest(new { error = "Cart is empty." });

        // Create Order
        var order = new Order { UserId = uid };

        foreach (var i in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.Product.Price
            });
            i.Product.Stock -= i.Quantity;
        }

        // Apply coupon if exists
        decimal total = order.Items.Sum(x => x.UnitPrice * x.Quantity);
        decimal discount = 0;
        if (!string.IsNullOrEmpty(req.CouponCode))
        {
            var coupon = await _db.Coupons.FirstOrDefaultAsync(c =>
                c.Code == req.CouponCode &&
                c.IsActive &&
                c.ExpiresAt > DateTime.UtcNow);

            if (coupon != null)
                discount = Math.Round(total * coupon.DiscountPercent / 100m, 2);
        }

        order.Total = total - discount;

        // Add Order
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Save Shipping Details
        var user = await _db.Users.FindAsync(uid);

        var shipping = new ShippingDetail
        {
            UserId = uid,
            User = user,
            OrderId = order.Id,
            FirstName = req.FirstName,
            LastName = req.LastName,
            Country = req.Country,
            StreetAddress = req.StreetAddress,
            City = req.City,
            State = req.State,
            Postcode = req.Postcode,
            Phone = req.Phone,
            Email = req.Email
        };
        _db.ShippingDetails.Add(shipping);

        // Clear Cart
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Order placed successfully!",
            orderId = order.Id,
            total = order.Total,
            discount
        });
    }

    //Apply coupon
    [HttpPost("apply-coupon")]
    public async Task<IActionResult> ApplyCoupon(ApplyCouponDto dto)
    {
        var uid = UserId();
        var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.Code == dto.Code && c.IsActive && c.ExpiresAt > DateTime.UtcNow);
        if (coupon == null) return BadRequest(new { error = "Invalid or expired coupon." });

        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstAsync(c => c.UserId == uid);
        var total = cart.Items.Sum(i => i.Product.Price * i.Quantity);
        var discount = Math.Round(total * coupon.DiscountPercent / 100m, 2);
        var final = total - discount;
        return Ok(new { message = "Coupon applied!", code = dto.Code, discount, final });
    }
}
