namespace ShopForHome.Api.Models;

public class ShippingDetail
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public  User? User { get; set; }
    public int OrderId { get; set; }
    public  Order? Order { get; set; }

    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Country { get; set; } = "";
    public string StreetAddress { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Postcode { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}

