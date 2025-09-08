using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Xunit;
using System.Linq;
using System.Threading.Tasks;

public class CartControllerTests
{
    private readonly AppDbContext _db;
    private readonly CartController _controller;
    private readonly int testUserId = 1;

    public CartControllerTests()
    {
        // In-memory DbContext
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);

        // Seed a user with required PasswordHash
        var hasher = new PasswordHasher<User>();
        var user = new User
        {
            Id = testUserId,
            UserName = "testuser",
            Email = "test@test.com",
            PasswordHash = hasher.HashPassword(null!, "Password123!")
        };
        _db.Users.Add(user);

        // Seed products
        _db.Products.Add(new Product { Id = 1, Name = "Product 1", Price = 100 });
        _db.Products.Add(new Product { Id = 2, Name = "Product 2", Price = 50 });

        _db.SaveChanges();

        // Create controller with fake user identity
        _controller = new CartController(_db);

        var claimsUser = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, testUserId.ToString())
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsUser }
        };
    }


    [Fact]
    public async Task Add_ShouldAddProductToCart()
    {
        var dto = new AddCartItemDto(ProductId: 1, Quantity: 2);
        var result = await _controller.Add(dto);
        var okResult = Assert.IsType<OkObjectResult>(result);

        dynamic data = okResult.Value;
        Assert.Equal("Product added to cart!", (string)data.Message);

        var cart = await _db.Carts.Include(c => c.Items).FirstAsync(c => c.UserId == testUserId);
        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items.First().Quantity);
    }

    [Fact]
    public async Task Update_ShouldChangeQuantity()
    {
        // First add a cart with an item
        var cart = new Cart { UserId = testUserId };
        var cartItem = new CartItem { ProductId = 1, Quantity = 1 };
        cart.Items.Add(cartItem);
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();

        var dto = new UpdateCartItemDto(CartItemId: cartItem.Id, Quantity: 5);
        var result = await _controller.Update(dto);
        var okResult = Assert.IsType<OkObjectResult>(result);

        dynamic data = okResult.Value;
        Assert.Equal("Cart updated!", (string)data.Message);

        var updatedItem = await _db.CartItems.FindAsync(cartItem.Id);
        Assert.Equal(5, updatedItem.Quantity);
    }

    [Fact]
    public async Task Remove_ShouldDeleteItem()
    {
        var cart = new Cart { UserId = testUserId };
        var item = new CartItem { ProductId = 1, Quantity = 1 };
        cart.Items.Add(item);
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();

        var result = await _controller.Remove(item.Id);
        var okResult = Assert.IsType<OkObjectResult>(result);

        dynamic data = okResult.Value;
        Assert.Equal("Item removed!", (string)data.Message);

        Assert.Null(await _db.CartItems.FindAsync(item.Id));
    }

    [Fact]
    public async Task Clear_ShouldRemoveAllItems()
    {
        var cart = new Cart { UserId = testUserId };
        cart.Items.Add(new CartItem { ProductId = 1, Quantity = 1 });
        cart.Items.Add(new CartItem { ProductId = 2, Quantity = 3 });
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();

        var result = await _controller.Clear();
        var okResult = Assert.IsType<OkObjectResult>(result);

        dynamic data = okResult.Value;
        Assert.Equal("Cart cleared!", (string)data.Message);

        var clearedCart = await _db.Carts.Include(c => c.Items).FirstAsync(c => c.UserId == testUserId);
        Assert.Empty(clearedCart.Items);
    }
}
