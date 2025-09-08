using ShopForHome.Api.Models;

namespace ShopForHome.Api.Services;

public interface IProductService
{
    IQueryable<Product> Query();
    Task<Product> CreateAsync(Product p);
    Task<Product?> UpdateAsync(int id, Product p);
    Task<bool> DeleteAsync(int id);
}
