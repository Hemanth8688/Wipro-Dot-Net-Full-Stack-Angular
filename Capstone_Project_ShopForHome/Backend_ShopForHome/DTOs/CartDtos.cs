namespace ShopForHome.Api.DTOs;

public record AddCartItemDto(int ProductId, int Quantity);
public record UpdateCartItemDto(int CartItemId, int Quantity);
public record ApplyCouponDto(string Code);
