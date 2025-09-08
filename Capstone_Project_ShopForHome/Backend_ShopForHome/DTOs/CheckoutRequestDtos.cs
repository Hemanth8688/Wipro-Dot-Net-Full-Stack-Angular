namespace ShopForHome.Api.DTOs;

public class CheckoutRequest
{
    // Shipping details
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string StreetAddress { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Postcode { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;

    // Coupon (optional)
    public string? CouponCode { get; set; }
}
