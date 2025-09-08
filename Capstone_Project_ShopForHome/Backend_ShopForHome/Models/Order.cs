namespace ShopForHome.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = default!;
    public DateTimeOffset PlacedAt { get; set; } = DateTimeOffset.UtcNow;
    public decimal Total { get; set; }
    public  ShippingDetail? ShippingDetail { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}