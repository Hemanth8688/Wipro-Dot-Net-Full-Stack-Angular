namespace ShopForHome.Api.DTOs;

public record RegisterRequest(string UserName, string Email, string Password);
public record LoginRequest(string UserName, string Password);
public record AuthUserResponse(int Id, string Username, string[] Roles);
public record AuthResponse(string Token, int ExpiresIn, AuthUserResponse User);

