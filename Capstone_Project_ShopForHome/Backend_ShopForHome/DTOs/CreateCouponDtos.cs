public class CreateCouponDto
{
    public string Code { get; set; } = default!;
    public int DiscountPercent { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}
