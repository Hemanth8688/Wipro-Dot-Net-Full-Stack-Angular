using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using ShopForHome.Api.Security;
using Xunit;

public class AuthControllerTests
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly Mock<IJwtTokenService> _jwtMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        // In-memory DbContext
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        _db = new AppDbContext(options);

        _hasher = new PasswordHasher<User>();
        _jwtMock = new Mock<IJwtTokenService>();

        _jwtMock.Setup(j => j.CreateAsync(It.IsAny<int>()))
            .ReturnsAsync(("mockToken", 3600)); // tuple of (string, int)

        _controller = new AuthController(_db, _hasher, _jwtMock.Object);

        // Mock HttpContext.Session
        var httpContext = new DefaultHttpContext();
        httpContext.Session = new MockHttpSession();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Seed Roles
        if (!_db.Roles.Any())
        {
            _db.Roles.Add(new Role { Id = 1, Name = "User" });
            _db.SaveChanges();
        }
    }

    [Fact]
    public async Task Register_ShouldCreateUser_ReturnOk()
    {
        var req = new RegisterRequest("testuser", "test@test.com", "Password123!");

        var result = await _controller.Register(req);
        var okResult = Assert.IsType<OkObjectResult>(result);

        var authResponse = Assert.IsType<AuthResponse>(okResult.Value);
        dynamic data = authResponse.User;

        Assert.Equal("testuser", (string)data.Username);
        Assert.Contains("User", (IEnumerable<string>)data.Roles);
    }

    [Fact]
    public async Task Register_DuplicateUserName_ShouldReturnBadRequest()
    {
        // Pre-add user
        _db.Users.Add(new User { UserName = "testuser", Email = "dup@test.com", PasswordHash = _hasher.HashPassword(null!, "pass") });
        _db.SaveChanges();

        var req = new RegisterRequest("testuser", "test@test.com", "Password123!");
        var result = await _controller.Register(req);
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var msg = Assert.IsType<MessageResponseDto>(badRequest.Value);
        Assert.Equal("Username already exists.", msg.Message);
    }

    [Fact]
    public async Task Login_ValidUser_ShouldReturnOk()
    {
        var user = new User
        {
            UserName = "loginuser",
            Email = "login@test.com",
            PasswordHash = _hasher.HashPassword(null!, "Password123!")
        };
        _db.Users.Add(user);
        _db.SaveChanges();

        // Assign role
        var roleUser = _db.Roles.First(r => r.Name == "User");
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleUser.Id });
        _db.SaveChanges();

        var req = new LoginRequest("loginuser", "Password123!");
        var result = await _controller.Login(req);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var authResponse = Assert.IsType<AuthResponse>(okResult.Value);
        dynamic data = authResponse.User;

        Assert.Equal("loginuser", data.Username);
        Assert.Contains("User", data.Roles);
    }

    [Fact]
    public async Task Login_InvalidPassword_ShouldReturnUnauthorized()
    {
        var user = new User
        {
            UserName = "invaliduser",
            Email = "invalid@test.com",
            PasswordHash = _hasher.HashPassword(null!, "CorrectPassword123!")
        };
        _db.Users.Add(user);
        _db.SaveChanges();

        // Attempt login with wrong password
        var req = new LoginRequest("invaliduser", "WrongPassword!");
        var result = await _controller.Login(req);

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        var msg = Assert.IsType<MessageResponseDto>(unauthorized.Value);
        Assert.Equal("Invalid credentials.", msg.Message);
    }

    [Fact]
    public void Me_WithSession_ShouldReturnUserInfo()
    {
        _controller.HttpContext.Session.SetInt32("UserId", 1);
        _controller.HttpContext.Session.SetString("UserName", "sessionuser");
        _controller.HttpContext.Session.SetString("Roles", "User");

        var result = _controller.Me();
        var okResult = Assert.IsType<OkObjectResult>(result);

        dynamic data = okResult.Value;
        Assert.Equal(1, data.Id);
        Assert.Equal("sessionuser", data.Username);
        Assert.Contains("User", data.Roles);
    }

    [Fact]
    public void Logout_ShouldClearSession_ReturnOk()
    {
        _controller.HttpContext.Session.SetInt32("UserId", 1);
        var result = _controller.Logout();
        var okResult = Assert.IsType<OkObjectResult>(result);

        var msg = Assert.IsType<MessageResponseDto>(okResult.Value);
        Assert.Equal("Logged out successfully.", msg.Message);
        Assert.Null(_controller.HttpContext.Session.GetInt32("UserId"));
    }
}

// --------------------- Mock Session ---------------------
public class MockHttpSession : ISession
{
    private readonly Dictionary<string, byte[]> _sessionStorage = new();

    public IEnumerable<string> Keys => _sessionStorage.Keys;
    public string Id => "mock-session";
    public bool IsAvailable => true;

    public void Clear() => _sessionStorage.Clear();
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public void Remove(string key) => _sessionStorage.Remove(key);
    public void Set(string key, byte[] value) => _sessionStorage[key] = value;
    public bool TryGetValue(string key, out byte[] value) => _sessionStorage.TryGetValue(key, out value);
}
