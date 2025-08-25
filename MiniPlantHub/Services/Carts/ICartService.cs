using MiniPlantHub.Data.DTOs.RequestDtos.Carts;
using MiniPlantHub.Data.DTOs.ResponseDtos.Carts;

namespace MiniPlantHub.Services.Carts;

public interface ICartService
{
    Task<CartItemDto> AddToCartAsync(string sessionId, AddToCartDto dto);
    Task<CartResponseDto> GetCartAsync(string sessionId, int? userId = null);
    Task<CartItemDto> UpdateCartItemAsync(string sessionId, UpdateCartItemDto dto);
    Task RemoveFromCartAsync(string sessionId, int productId);
    Task ClearCartAsync(string sessionId);
    Task<int> GetCartItemCountAsync(string sessionId);
}