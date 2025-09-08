using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Models;
using ShopForHome.Api.Security;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly IJwtTokenService _jwt;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher, IJwtTokenService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    // ----------------- REGISTER -----------------
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == req.UserName))
            return BadRequest(new MessageResponseDto { Message="Username already exists." });

        var user = new User
        {
            UserName = req.UserName,
            Email = req.Email,
            PasswordHash = _hasher.HashPassword(null!, req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Assign default "User" role
        var roleUser = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "User");
        if (roleUser != null)
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleUser.Id });

        // Initialize cart and wishlist
        _db.Carts.Add(new Cart { UserId = user.Id });
        _db.Wishlists.Add(new Wishlist { UserId = user.Id });

        await _db.SaveChangesAsync();

        var (token, exp) = await _jwt.CreateAsync(user.Id);

        // Save session
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.UserName);
        HttpContext.Session.SetString("Roles", "User");

        var authUser = new AuthUserResponse(
            Id: user.Id,
            Username: user.UserName,
            Roles: new[] { "User" }
        );

        return Ok(new AuthResponse(token, exp, authUser));
    }

    // ----------------- LOGIN -----------------
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserName == req.UserName);

        if (user == null)
            return Unauthorized(new MessageResponseDto { Message = "Invalid credentials." });

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new MessageResponseDto { Message = "Invalid credentials." });

        var (token, exp) = await _jwt.CreateAsync(user.Id);

        // Save session
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.UserName);
        HttpContext.Session.SetString("Roles", string.Join(",", user.UserRoles.Select(r => r.Role.Name)));

        var authUser = new AuthUserResponse(
            Id: user.Id,
            Username: user.UserName,
            Roles: user.UserRoles.Select(r => r.Role.Name).ToArray()
        );

        return Ok(new AuthResponse(token, exp, authUser));
    }

    // ----------------- GET CURRENT SESSION -----------------
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return Unauthorized(new MessageResponseDto { Message = "Session expired or not logged in." });

        var username = HttpContext.Session.GetString("UserName");
        var roles = HttpContext.Session.GetString("Roles")?.Split(',') ?? Array.Empty<string>();

        var authUser = new AuthUserResponse(
            Id: userId.Value,
            Username: username!,
            Roles: roles
        );

        return Ok(authUser);
    }

    // ----------------- LOGOUT -----------------
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new MessageResponseDto { Message = "Logged out successfully." });
    }
}
