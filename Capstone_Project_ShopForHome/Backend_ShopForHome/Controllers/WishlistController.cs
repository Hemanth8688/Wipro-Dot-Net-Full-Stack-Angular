using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;
using System.Security.Claims;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly AppDbContext _db;
    public WishlistController(AppDbContext db) => _db = db;

    // Safe method to get the current authenticated user ID
    private int? UserId()
    {
        // Try "sub" claim first, then default NameIdentifier
        var idClaim = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idClaim == null) return null;
        return int.TryParse(idClaim, out int id) ? id : null;
    }

    // GET: api/wishlist
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var uid = UserId();
        if (uid == null) return Unauthorized();

        var wishlist = await _db.Wishlists
            .Include(w => w.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(w => w.UserId == uid.Value);

        if (wishlist == null)
            return Ok(new { items = Array.Empty<object>() });

        return Ok(new
        {
            items = wishlist.Items.Select(i => new
            {
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.Product.Price,
                i.Product.ImageUrl
            })
        });
    }

    // POST: api/wishlist/add/{productId}
    [HttpPost("add/{productId:int}")]
    public async Task<IActionResult> Add(int productId)
    {
        var uid = UserId();
        if (uid == null) return Unauthorized();

        // Check product exists
        var product = await _db.Products.FindAsync(productId);
        if (product == null) return NotFound(new { message = "Product not found" });

        var wishlist = await _db.Wishlists
            .Include(w => w.Items)
            .FirstOrDefaultAsync(w => w.UserId == uid.Value)
            ?? new Wishlist { UserId = uid.Value };

        if (wishlist.Id == 0) _db.Wishlists.Add(wishlist);

        if (!wishlist.Items.Any(i => i.ProductId == productId))
            wishlist.Items.Add(new WishlistItem { ProductId = productId });

        await _db.SaveChangesAsync();
        return Ok(new { message = "Added to wishlist!" });
    }


    // DELETE: api/wishlist/delete/{itemId}
    [HttpDelete("delete/{itemId:int}")]
    public async Task<IActionResult> Remove(int itemId)
    {
        var uid = UserId();
        if (uid == null) return Unauthorized();

        var item = await _db.WishlistItems
            .Include(i => i.Wishlist)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Wishlist.UserId == uid.Value);

        if (item == null) return NotFound();

        _db.WishlistItems.Remove(item);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Removed from wishlist!" });
    }

    // DELETE: api/wishlist/clear/{itemId}
    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var uid = UserId();
        if (uid == null) return Unauthorized();

        var wishlist = await _db.Wishlists.Include(w => w.Items)
                        .FirstOrDefaultAsync(w => w.UserId == uid.Value);

        if (wishlist == null) return Ok(new { message = "Wishlist already empty" });

        _db.WishlistItems.RemoveRange(wishlist.Items);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Wishlist cleared!" });
    }
}
