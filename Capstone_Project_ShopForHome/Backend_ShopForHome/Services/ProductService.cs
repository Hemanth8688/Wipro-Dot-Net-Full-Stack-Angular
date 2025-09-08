using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;

namespace ShopForHome.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    public ProductService(AppDbContext db) => _db = db;

    public IQueryable<Product> Query() =>
        _db.Products.AsNoTracking().Include(p => p.Category);

    public async Task<Product> CreateAsync(Product p)
    {
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return p;
    }

    public async Task<Product?> UpdateAsync(int id, Product p)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing == null) return null;
        existing.Name = p.Name;
        existing.Description = p.Description;
        existing.Price = p.Price;
        existing.Rating = p.Rating;
        existing.Stock = p.Stock;
        existing.CategoryId = p.CategoryId;
        existing.ImageUrl = p.ImageUrl;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing == null) return false;
        _db.Products.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
