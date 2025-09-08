using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Services;
using ShopForHome.Api.Models;
using ShopForHome.Api.DTOs;
using Microsoft.AspNetCore.Mvc;


public class ProductsControllerTests
{
    private readonly ProductsController _controller;
    private readonly AppDbContext _dbContext;
    private readonly IProductService _service;

    public ProductsControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDb_Controller")
            .Options;

        _dbContext = new AppDbContext(options);

        // Optional: seed categories for Include
        _dbContext.Categories.Add(new Category { Id = 1, Name = "Electronics" });
        _dbContext.SaveChanges();

        _service = new ProductService(_dbContext);
        _controller = new ProductsController(_dbContext, _service);
    }

    public ProductsController Controller => _controller;

    [Fact]
    public async Task Get_ShouldReturnListOfProducts()
    {
        _dbContext.Products.Add(new Product { Id=1, Name="Laptop", Price=1000, Stock=5, CategoryId=1 });
        _dbContext.SaveChanges();

        var result = await Controller.Get(null, null, null, null);
        var okResult = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsType<List<ProductDtos>>(okResult.Value);
        Assert.Single(products);
    }
}
