using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Models;

namespace ShopForHome.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
    // DbSets represent tables in the database
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<UserCoupon> UserCoupons => Set<UserCoupon>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();

    // Configure relationships and constraints
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // User unique constraints
        b.Entity<User>().HasIndex(x => x.UserName).IsUnique();
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();

        // Composite key for UserRole
        b.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });

        // Relationships for UserRole (many-to-many User <-> Role)
        b.Entity<UserRole>()
            .HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
        b.Entity<UserRole>()
            .HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);

        // Composite key for UserCoupon
        b.Entity<UserCoupon>().HasKey(x => new { x.UserId, x.CouponId });

        // One-to-one: Order <-> ShippingDetail (cascade delete)
        b.Entity<Order>()
            .HasOne(o => o.ShippingDetail)
            .WithOne(s => s.Order)
            .HasForeignKey<ShippingDetail>(s => s.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        //// ShippingDetail belongs to User (restrict delete)
        b.Entity<ShippingDetail>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
