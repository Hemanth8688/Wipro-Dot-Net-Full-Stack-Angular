using Xunit;
using ShopForHome.Api.Services;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class ProductServiceTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(System.Guid.NewGuid().ToString()) // unique DB per test
            .Options;
        var db = new AppDbContext(options);
        db.Categories.Add(new Category { Id = 1, Name = "Electronics" });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task CreateAsync_ShouldAddProduct()
    {
        var db = GetInMemoryDb();
        var service = new ProductService(db);

        var product = new Product { Name = "Laptop", Price = 1000, Stock = 5, CategoryId = 1 };
        var result = await service.CreateAsync(product);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.Name);
        Assert.Single(db.Products);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyExistingProduct()
    {
        var db = GetInMemoryDb();
        var service = new ProductService(db);
        var product = await service.CreateAsync(new Product { Name = "Laptop", Price = 1000, Stock = 5, CategoryId = 1 });

        product.Price = 1200;
        var updated = await service.UpdateAsync(product.Id, product);

        Assert.NotNull(updated);
        Assert.Equal(1200, updated.Price);
    }

    [Fact]
    public async Task UpdateAsync_NonExistentProduct_ShouldReturnNull()
    {
        var db = GetInMemoryDb();
        var service = new ProductService(db);

        var result = await service.UpdateAsync(999, new Product { Name = "Invalid" });
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveProduct()
    {
        var db = GetInMemoryDb();
        var service = new ProductService(db);
        var product = await service.CreateAsync(new Product { Name = "Tablet", Price = 300, Stock = 7, CategoryId = 1 });

        var result = await service.DeleteAsync(product.Id);

        Assert.True(result);
        Assert.Empty(db.Products);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentProduct_ShouldReturnFalse()
    {
        var db = GetInMemoryDb();
        var service = new ProductService(db);

        var result = await service.DeleteAsync(999);
        Assert.False(result);
    }
}
