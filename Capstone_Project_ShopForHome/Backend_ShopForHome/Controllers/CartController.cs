using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using System.Security.Claims;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;
    public CartController(AppDbContext db) => _db = db;

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("sub")!);

    //Get Cart
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var uid = UserId();
        var cart = await _db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == uid) ?? new Cart { UserId = uid };

        return Ok(new
        {
            cartId = cart.Id,
            items = cart.Items.Select(i => new { i.Id, i.ProductId, i.Product.Name, i.Product.Price, i.Quantity, total = i.Product.Price * i.Quantity }),
            grandTotal = cart.Items.Sum(i => i.Product.Price * i.Quantity)
        });
    }

    //Add to cart
    [HttpPost("add")]
    public async Task<IActionResult> Add(AddCartItemDto dto)
    {
        var uid = UserId();
        var cart = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == uid) ?? new Cart { UserId = uid };

        if (cart.Id == 0) _db.Carts.Add(cart);

        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product == null) return NotFound(new { error = "Product not found." });

        var item = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (item == null) cart.Items.Add(new CartItem { ProductId = dto.ProductId, Quantity = dto.Quantity });
        else item.Quantity += dto.Quantity;

        await _db.SaveChangesAsync();
        return Ok(new MessageResponseDto { Message = "Product added to cart!" });
    }

    //Update Cart
    [HttpPut("update")]
    public async Task<IActionResult> Update(UpdateCartItemDto dto)
    {
        var uid = UserId();
        var item = await _db.CartItems.Include(i => i.Cart).FirstOrDefaultAsync(i => i.Id == dto.CartItemId && i.Cart.UserId == uid);
        if (item == null) return NotFound();
        item.Quantity = Math.Max(1, dto.Quantity);
        await _db.SaveChangesAsync();

        return Ok(new MessageResponseDto { Message = "Cart updated!" });
    }

    //Delete Cart
    [HttpDelete("delete/{cartItemId:int}")]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var uid = UserId();
        var item = await _db.CartItems.Include(i => i.Cart).FirstOrDefaultAsync(i => i.Id == cartItemId && i.Cart.UserId == uid);
        if (item == null) return NotFound();
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();

        return Ok(new MessageResponseDto { Message = "Item removed!" });
    }

    //Clear Cart
    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var uid = UserId();
        var cart = await _db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == uid);

        if (cart == null || !cart.Items.Any())
        {

            return Ok(new MessageResponseDto { Message = "Cart already empty." });
        }

        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();

        return Ok(new MessageResponseDto { Message = "Cart cleared!" });
    }





}
