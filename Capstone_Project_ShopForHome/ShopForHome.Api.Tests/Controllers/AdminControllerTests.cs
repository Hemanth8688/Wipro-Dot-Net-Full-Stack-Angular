using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;
using ShopForHome.Api.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using ShopForHome.Api.Security;


namespace ShopForHome.Api.Tests.Controllers
{
    public class AdminControllerTests
    {
        private readonly AdminController _controller;
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _hasher;

        public AdminControllerTests()
        {
            // Use InMemory database for testing
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _db = new AppDbContext(options);

            // Seed roles
            _db.Roles.AddRange(
                new Role { Id = 1, Name = "User" },
                new Role { Id = 2, Name = "Admin" }
            );
            _db.SaveChanges();

            // Use real password hasher
            _hasher = new PasswordHasher<User>();

            _controller = new AdminController(_db, _hasher);
        }

        // ----------------- USERS CRUD -----------------

        [Fact]
        public async Task Users_ShouldReturnAllUsers()
        {
            // Arrange
            _db.Users.Add(new User { UserName = "Alice", Email = "alice@test.com", PasswordHash = "hash" });
            _db.Users.Add(new User { UserName = "Bob", Email = "bob@test.com", PasswordHash = "hash" });
            _db.SaveChanges();

            // Act
            var result = await _controller.Users();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var users = Assert.IsAssignableFrom<IEnumerable<dynamic>>(okResult.Value);
            Assert.Equal(2, users.Count());
        }

        [Fact]
        public async Task GetUser_ValidId_ShouldReturnUser()
        {
            // Arrange
            var user = new User { UserName = "Alice", Email = "alice@test.com", PasswordHash = "hash" };
            _db.Users.Add(user);
            _db.SaveChanges();

            // Act
            var result = await _controller.GetUser(user.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            dynamic data = okResult.Value;
            Assert.Equal("Alice", data.UserName);
            Assert.Equal("alice@test.com", data.Email);
        }

        [Fact]
        public async Task CreateUser_ValidDto_ShouldReturnCreated()
        {
            // Arrange
            var dto = new CreateUserDto
            {
                UserName = "Charlie",
                Email = "charlie@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _controller.CreateUser(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            dynamic data = createdResult.Value;
            Assert.Equal("Charlie", data.UserName);
            Assert.Equal("charlie@test.com", data.Email);
        }

        [Fact]
        public async Task CreateUser_DuplicateEmail_ShouldReturnBadRequest()
        {
            // Arrange
            _db.Users.Add(new User { UserName = "Alice", Email = "alice@test.com", PasswordHash = "hash" });
            _db.SaveChanges();

            var dto = new CreateUserDto
            {
                UserName = "Alice2",
                Email = "alice@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _controller.CreateUser(dto);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Email already exists.", badRequest.Value);
        }

        [Fact]
        public async Task DeleteUser_ValidId_ShouldReturnNoContent()
        {
            // Arrange
            var user = new User { UserName = "Alice", Email = "alice@test.com", PasswordHash = "hash" };
            _db.Users.Add(user);
            _db.SaveChanges();

            // Act
            var result = await _controller.DeleteUser(user.Id);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_db.Users);
        }

        // ----------------- STOCK MANAGEMENT -----------------

        [Fact]
public async Task LowStock_ShouldReturnProductsUnder10()
{
    // Arrange
    _db.Products.AddRange(
        new Product { Name = "Prod1", Stock = 5 },
        new Product { Name = "Prod2", Stock = 15 },
        new Product { Name = "Prod3", Stock = 8 }
    );
    _db.SaveChanges();

    // Act
    var result = await _controller.LowStock();

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);

    // Cast to a concrete type
    var data = Assert.IsAssignableFrom<List<ProductStockDto>>(okResult.Value);

    // Check stock < 10
    Assert.All(data, item => Assert.True((int)item.Stock < 10));
}


        [Fact]
public async Task GetStock_ShouldReturnAllProducts()
{
    // Arrange
    _db.Products.AddRange(
        new Product { Name = "Prod1", Stock = 5 },
        new Product { Name = "Prod2", Stock = 15 }
    );
    _db.SaveChanges();

    // Act
    var result = await _controller.GetStock();

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);

    // Cast to a concrete type
    var data = Assert.IsAssignableFrom<List<ProductStockDto>>(okResult.Value);

    Assert.Equal(2, data.Count);
}

    }
}
