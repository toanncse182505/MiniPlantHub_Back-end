namespace MiniPlantHub.Repositories.Carts;

public interface ICartRepository
{
    Task AddToCartAsync(string sessionId, int? userId, int productId, int quantity);
    Task<Dictionary<int, int>> GetCartItemsAsync(string sessionId, int? userId);
    Task UpdateCartItemAsync(string sessionId, int? userId, int productId, int quantity);
    Task RemoveFromCartAsync(string sessionId, int? userId, int productId);
    Task ClearCartAsync(string sessionId, int? userId);
    Task MergeCartAsync(string sessionId, int userId);
    Task<int> GetCartItemCountAsync(string sessionId, int? userId);
}