using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Models;

namespace ShopForHome.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = "User" },
                new Role { Name = "Admin" }
            );
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Furniture" },
                new Category { Name = "Home Décor" },
                new Category { Name = "Lighting" }
            );
        }

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Name = "Modern Sofa", Description = "Comfortable 3-seater", Price = 49999, Rating = 4.5m, Stock = 25, CategoryId = 1, ImageUrl = "/assets/images/sofa.jpg" },
                new Product { Name = "Coffee Table", Description = "Wooden finish table", Price = 8999, Rating = 4.2m, Stock = 50, CategoryId = 1, ImageUrl = "/assets/images/coffeetable.jpg" },
                new Product { Name = "Wall Art Set", Description = "Abstract 3-piece", Price = 3999, Rating = 4.0m, Stock = 100, CategoryId = 2, ImageUrl = "/assets/images/wallart.jpg" },
                new Product { Name = "Floor Lamp", Description = "Warm LED", Price = 5999, Rating = 4.3m, Stock = 40, CategoryId = 3, ImageUrl = "/assets/images/floorlamp.jpg" },
                new Product { Name = "Pendant Light", Description = "Industrial style", Price = 7999, Rating = 4.1m, Stock = 35, CategoryId = 3, ImageUrl = "/assets/images/pendant.jpg" }
            );
        }
        

        if (!await db.Coupons.AnyAsync())
        {
            db.Coupons.AddRange(
                new Coupon { Code = "WELCOME10", DiscountPercent = 10, ExpiresAt = DateTime.UtcNow.AddDays(30), IsActive = true },
                new Coupon { Code = "FESTIVE15", DiscountPercent = 15, ExpiresAt = DateTime.UtcNow.AddDays(15), IsActive = true }
            );
        }

        if (!await db.Users.AnyAsync())
        {
            var admin = new User { UserName = "admin", Email = "admin@shopforhome.com" };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

            var user = new User { UserName = "user1", Email = "user1@shopforhome.com" };
            user.PasswordHash = hasher.HashPassword(user, "User@123");

            db.Users.AddRange(admin, user);
            await db.SaveChangesAsync();

            var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
            var userRole = await db.Roles.FirstAsync(r => r.Name == "User");

            db.UserRoles.AddRange(
                new UserRole { UserId = admin.Id, RoleId = adminRole.Id },
                new UserRole { UserId = admin.Id, RoleId = userRole.Id },
                new UserRole { UserId = user.Id, RoleId = userRole.Id }
            );

            // Init cart & wishlist
            db.Carts.AddRange(new Cart { UserId = admin.Id }, new Cart { UserId = user.Id });
            db.Wishlists.AddRange(new Wishlist { UserId = admin.Id }, new Wishlist { UserId = user.Id });
        }

        await db.SaveChangesAsync();
    }
}
