namespace ShopForHome.Api.DTOs;

public class UpdateUserDto
{
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Password { get; set; }   // optional, update only if provided
    public string Role { get; set; } = "User"; // Admin/User
}
