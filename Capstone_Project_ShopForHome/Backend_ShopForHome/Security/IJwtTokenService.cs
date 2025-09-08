namespace ShopForHome.Api.Security;

public interface IJwtTokenService
{
    Task<(string token, int expiresIn)> CreateAsync(int userId);
}
