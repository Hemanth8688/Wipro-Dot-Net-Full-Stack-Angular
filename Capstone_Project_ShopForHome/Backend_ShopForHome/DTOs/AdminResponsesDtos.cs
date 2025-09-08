// DTOs/AdminResponses.cs
namespace ShopForHome.Api.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = "User"; // default is User
    }

    public class MessageResponseDto
    {
        public string Message { get; set; } = null!;
    }

    public class ProductStockDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Stock { get; set; }
    }
}
