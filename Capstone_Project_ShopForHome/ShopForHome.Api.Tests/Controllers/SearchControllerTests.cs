using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;

public class SearchControllerTests
{
    private readonly AppDbContext _db;
    private readonly SearchController _controller;

    public SearchControllerTests()
    {
        // In-memory DbContext
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("SearchTestDb")
            .Options;

        _db = new AppDbContext(options);

        // Seed sample products
        if (!_db.Products.Any())
        {
            var category1 = new Category { Id = 1, Name = "Phones" };
            var category2 = new Category { Id = 2, Name = "Wearables" };
            var category3 = new Category { Id = 3, Name = "Computers" };
            _db.Categories.AddRange(category1, category2, category3);

            _db.Products.AddRange(
                new Product { Id = 1, Name = "Apple iPhone", Price = 1000, Description = "Smartphone", Category = category1 },
                new Product { Id = 2, Name = "Samsung Galaxy", Price = 900, Description = "Android phone", Category = category1 },
                new Product { Id = 3, Name = "Apple Watch", Price = 400, Description = "Smartwatch", Category = category2 },
                new Product { Id = 4, Name = "Laptop", Price = 1500, Description = "Gaming Laptop", Category = category3 }
            );
            _db.SaveChanges();
        }

        _controller = new SearchController(_db);
    }

    [Fact]
    public async Task Search_ShouldReturnEmptyArray_WhenQueryIsNullOrWhitespace()
    {
        foreach (var query in new string?[] { null, "", "   " })
        {
            var result = await _controller.Search(query);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<List<ProductDtos>>(okResult.Value);
            Assert.Empty(data);
        }
    }

    [Fact]
    public async Task Search_ShouldReturnProducts_WhenQueryMatchesName()
    {
        var result = await _controller.Search("Apple");
        var okResult = Assert.IsType<OkObjectResult>(result);

        var data = Assert.IsAssignableFrom<List<ProductDtos>>(okResult.Value);
        Assert.Equal(2, data.Count);
        Assert.Contains(data, p => p.Name == "Apple iPhone");
        Assert.Contains(data, p => p.Name == "Apple Watch");
    }

    [Fact]
    public async Task Search_ShouldReturnProducts_WhenQueryMatchesDescription()
    {
        var result = await _controller.Search("Gaming");
        var okResult = Assert.IsType<OkObjectResult>(result);

        var data = Assert.IsAssignableFrom<List<ProductDtos>>(okResult.Value);
        Assert.Single(data);
        Assert.Equal("Laptop", data.First().Name);
    }

    [Fact]
    public async Task Search_ShouldReturnEmpty_WhenNoMatchFound()
    {
        var result = await _controller.Search("NonExistentProduct");
        var okResult = Assert.IsType<OkObjectResult>(result);

        var data = Assert.IsAssignableFrom<List<ProductDtos>>(okResult.Value);
        Assert.Empty(data);
    }

    [Fact]
    public async Task Search_ShouldReturnSortedResultsByName()
    {
        var result = await _controller.Search("Apple");
        var okResult = Assert.IsType<OkObjectResult>(result);

        var data = Assert.IsAssignableFrom<List<ProductDtos>>(okResult.Value);
        var sorted = data.OrderBy(p => p.Name).ToList();

        Assert.Equal(sorted, data); 
    }
}
