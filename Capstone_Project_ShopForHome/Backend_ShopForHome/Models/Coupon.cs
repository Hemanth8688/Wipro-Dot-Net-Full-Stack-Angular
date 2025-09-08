namespace ShopForHome.Api.Models;

public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public int DiscountPercent { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
}