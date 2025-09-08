using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopForHome.Api;
using ShopForHome.Api.Data;
using System.Linq;
using ShopForHome.Api.Models;


namespace ShopForHome.Api.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Add InMemory DbContext
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("IntegrationTestDb");
                });

                // Optional: Seed test data
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                                db.Database.EnsureDeleted();

                db.Database.EnsureCreated();

                // Clear old data
                db.Categories.RemoveRange(db.Categories);
                db.Products.RemoveRange(db.Products);
                db.SaveChanges();


                db.Categories.Add(new Category { Id = 20, Name = "Electronics" });
                db.Products.Add(new Product { Id = 41, Name = "Laptop", Price = 1000, CategoryId = 20 });
                db.SaveChanges();
            });
        }
    }
}
