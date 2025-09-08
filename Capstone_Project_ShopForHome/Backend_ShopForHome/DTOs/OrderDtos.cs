namespace ShopForHome.Api.DTOs;
public class OrderDtos
{
    public int Id { get; set; }
    public DateTimeOffset PlacedAt { get; set; }
    public decimal Total { get; set; }
    public string Address { get; set; } = "";
    public List<OrderItemDtos> Items { get; set; } = new();
}