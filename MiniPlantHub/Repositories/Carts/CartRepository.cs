using StackExchange.Redis;
using IDatabase = Microsoft.EntityFrameworkCore.Storage.IDatabase;

namespace MiniPlantHub.Repositories.Carts;    

public class CartRepository : ICartRepository
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly StackExchange.Redis.IDatabase _db;

        public CartRepository(IConnectionMultiplexer redis)
        {
            _redis = redis;
            _db = _redis.GetDatabase();
        }

        private string GetCartKey(string sessionId, int? userId)
        {
            return userId.HasValue ? $"cart:user:{userId}" : $"cart:session:{sessionId}";
        }

        public async Task AddToCartAsync(string sessionId, int? userId, int productId, int quantity)
        {
            string cartKey = GetCartKey(sessionId, userId);

            // Increment quantity of product in Redis hash
            await _db.HashIncrementAsync(cartKey, productId.ToString(), quantity);

            // Set expiration: 7 days for guest, 30 days for logged users
            var expiration = userId.HasValue ? TimeSpan.FromDays(30) : TimeSpan.FromDays(7);
            await _db.KeyExpireAsync(cartKey, expiration);
        }

        public async Task<Dictionary<int, int>> GetCartItemsAsync(string sessionId, int? userId)
        {
            string cartKey = GetCartKey(sessionId, userId);
            var entries = await _db.HashGetAllAsync(cartKey);

            var cartItems = new Dictionary<int, int>();
            foreach (var entry in entries)
            {
                if (int.TryParse(entry.Name, out int productId))
                {
                    cartItems[productId] = (int)entry.Value;
                }
            }
            return cartItems;
        }

        public async Task UpdateCartItemAsync(string sessionId, int? userId, int productId, int quantity)
        {
            string cartKey = GetCartKey(sessionId, userId);

            if (quantity <= 0)
            {
                await _db.HashDeleteAsync(cartKey, productId.ToString());
            }
            else
            {
                await _db.HashSetAsync(cartKey, productId.ToString(), quantity);
            }
        }

        public async Task RemoveFromCartAsync(string sessionId, int? userId, int productId)
        {
            string cartKey = GetCartKey(sessionId, userId);
            await _db.HashDeleteAsync(cartKey, productId.ToString());
        }

        public async Task ClearCartAsync(string sessionId, int? userId)
        {
            string cartKey = GetCartKey(sessionId, userId);
            await _db.KeyDeleteAsync(cartKey);
        }

        public async Task MergeCartAsync(string sessionId, int userId)
        {
            string guestCartKey = $"cart:session:{sessionId}";
            string userCartKey = $"cart:user:{userId}";

            var guestItems = await _db.HashGetAllAsync(guestCartKey);
            foreach (var item in guestItems)
            {
                // Merge by adding quantities
                await _db.HashIncrementAsync(userCartKey, item.Name, (int)item.Value);
            }

            // Delete guest cart after merge
            await _db.KeyDeleteAsync(guestCartKey);
        }

        public async Task<int> GetCartItemCountAsync(string sessionId, int? userId)
        {
            var cartItems = await GetCartItemsAsync(sessionId, userId);
            return cartItems.Values.Sum();
        }
    }