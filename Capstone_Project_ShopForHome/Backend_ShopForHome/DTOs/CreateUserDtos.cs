namespace ShopForHome.Api.DTOs;

public class CreateUserDto
{
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Role { get; set; } = "User"; // default role is User
}
