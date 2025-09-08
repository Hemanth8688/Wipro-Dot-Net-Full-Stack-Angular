namespace ShopForHome.Api.Models;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public Cart? Cart { get; set; }
    public Wishlist? Wishlist { get; set; }
    
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
