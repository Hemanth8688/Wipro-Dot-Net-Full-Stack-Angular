using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.DTOs;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly AppDbContext _db;
    public SearchController(AppDbContext db) => _db = db;

    //Product Search
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        q = q?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(q)) 
            return Ok(new List<ProductDtos>());

        var results = await _db.Products
            .Where(p => p.Name.Contains(q) || (p.Description != null && p.Description.Contains(q)))
            .OrderBy(p => p.Name)
            .Select(p => new ProductDtos
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description ?? "",
                Price = p.Price,
                Rating = p.Rating,
                Stock = p.Stock,
                CategoryName = p.Category != null ? p.Category.Name : "",
                ImageUrl = p.ImageUrl ?? ""
            })
            .ToListAsync();

        return Ok(results);
    }
}
