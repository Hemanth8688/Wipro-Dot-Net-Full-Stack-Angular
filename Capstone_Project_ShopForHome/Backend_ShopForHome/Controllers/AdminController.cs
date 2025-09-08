using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;
using Microsoft.AspNetCore.Identity;
using ShopForHome.Api.DTOs;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AdminController(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // ----------------- USERS CRUD -----------------

    //Get users
    [HttpGet("users")]
    public async Task<IActionResult> Users()
    {
        var users = await _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .OrderBy(u => u.UserName)
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                Role = u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "User"
            })
            .ToListAsync();

        return Ok(users);
    }

    //Get user by id
    [HttpGet("users/{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var u = await _db.Users
            .Include(x => x.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (u == null) return NotFound();

        return Ok(new UserResponseDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            Role = u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "User"
        });
    }

    //Add user
    [HttpPost("users/add")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email already exists.");

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            CreatedAt = DateTime.UtcNow,
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);
        if (role != null)
        {
            user.UserRoles = new List<UserRole>
            {
                new UserRole { User = user, Role = role }
            };
        }

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new UserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Role = dto.Role
        });
    }

    //Update User
    [HttpPut("users/update/{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        user.UserName = dto.UserName;
        user.Email = dto.Email;

        if (!string.IsNullOrEmpty(dto.Role))
        {
            _db.UserRoles.RemoveRange(user.UserRoles);

            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);
            if (role == null)
                return BadRequest(new { error = "Invalid role." });

            user.UserRoles = new List<UserRole>
            {
                new UserRole { UserId = user.Id, RoleId = role.Id }
            };
        }

        await _db.SaveChangesAsync();

        return Ok(new UserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Role = user.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "User"
        });
    }

    //Delete User
    [HttpDelete("users/delete/{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return NotFound();

        _db.Users.Remove(u);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ----------------- STOCK MANAGEMENT -----------------
    [HttpGet("stock")]
    public async Task<IActionResult> GetStock()
    {
        var items = await _db.Products
            .Select(p => new ProductStockDto
            {
                Id = p.Id,
                Name = p.Name,
                Stock = p.Stock
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock()
    {
        var items = await _db.Products
            .Where(p => p.Stock < 10)
            .Select(p => new ProductStockDto
            {
                Id = p.Id,
                Name = p.Name,
                Stock = p.Stock
            })
            .ToListAsync();
        return Ok(items);
    }
}
