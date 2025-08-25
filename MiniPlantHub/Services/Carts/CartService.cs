using MiniPlantHub.Data.DTOs.RequestDtos.Carts;
using MiniPlantHub.Data.DTOs.ResponseDtos.Carts;
using MiniPlantHub.Repositories.Carts;
using MiniPlantHub.Repositories.Products;
using StackExchange.Redis;

namespace MiniPlantHub.Services.Carts;

    public class CartService : ICartService
    {
        private readonly IDatabase _redisDb;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<CartService> _logger;
        private const int CartExpiryHours = 24;

        public CartService(
            IConnectionMultiplexer redis,
            IProductRepository productRepository,
            ILogger<CartService> logger)
        {
            _redisDb = redis.GetDatabase();
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<CartItemDto> AddToCartAsync(string sessionId, AddToCartDto dto)
        {
            _logger.LogInformation($"AddToCart called - SessionId: {sessionId}, ProductId: {dto.ProductId}, Quantity: {dto.Quantity}");

            // Validate product
            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                _logger.LogWarning($"Product not found: {dto.ProductId}");
                throw new ArgumentException("Sản phẩm không tồn tại");
            }

            if (!product.IsActive)
            {
                _logger.LogWarning($"Product inactive: {dto.ProductId}");
                throw new ArgumentException("Sản phẩm đã ngừng kinh doanh");
            }

            var cartKey = GetCartKey(sessionId);
            _logger.LogInformation($"Using cart key: {cartKey}");

            // Get current quantity in cart
            var currentQuantityValue = await _redisDb.HashGetAsync(cartKey, dto.ProductId.ToString());
            var currentQuantity = 0;
            
            if (currentQuantityValue.HasValue)
            {
                int.TryParse(currentQuantityValue, out currentQuantity);
            }

            var newQuantity = currentQuantity + dto.Quantity;
            _logger.LogInformation($"Current quantity: {currentQuantity}, Adding: {dto.Quantity}, New quantity: {newQuantity}");

            // Check stock
            if (newQuantity > product.StockQuantity)
            {
                _logger.LogWarning($"Stock exceeded - Requested: {newQuantity}, Available: {product.StockQuantity}");
                throw new ArgumentException($"Số lượng yêu cầu ({newQuantity}) vượt quá số lượng trong kho ({product.StockQuantity})");
            }

            // Add to cart in Redis
            var setResult = await _redisDb.HashSetAsync(cartKey, dto.ProductId.ToString(), newQuantity);
            _logger.LogInformation($"Redis HashSet result: {setResult}");
            
            // Set expiry
            var expireResult = await _redisDb.KeyExpireAsync(cartKey, TimeSpan.FromHours(CartExpiryHours));
            _logger.LogInformation($"Redis KeyExpire result: {expireResult}");

            // Verify the data was saved
            var verifyValue = await _redisDb.HashGetAsync(cartKey, dto.ProductId.ToString());
            _logger.LogInformation($"Verification - saved value: {verifyValue}");

            return MapToCartItemDto(product, newQuantity);
        }

        public async Task<CartResponseDto> GetCartAsync(string sessionId, int? userId = null)
        {
            _logger.LogInformation($"GetCart called - SessionId: {sessionId}, UserId: {userId}");

            var cartKey = GetCartKey(sessionId);
            _logger.LogInformation($"Using cart key: {cartKey}");

            // Check if key exists
            var keyExists = await _redisDb.KeyExistsAsync(cartKey);
            _logger.LogInformation($"Cart key exists: {keyExists}");

            var cartItems = await _redisDb.HashGetAllAsync(cartKey);
            _logger.LogInformation($"Retrieved {cartItems.Length} items from Redis");

            var items = new List<CartItemDto>();

            foreach (var item in cartItems)
            {
                _logger.LogInformation($"Processing cart item - ProductId: {item.Name}, Quantity: {item.Value}");

                if (int.TryParse(item.Name, out int productId) && int.TryParse(item.Value, out int quantity))
                {
                    var product = await _productRepository.GetByIdAsync(productId);
                    if (product != null && product.IsActive)
                    {
                        items.Add(MapToCartItemDto(product, quantity));
                        _logger.LogInformation($"Added product to cart response: {product.Name}");
                    }
                    else
                    {
                        // Remove invalid items from cart
                        await _redisDb.HashDeleteAsync(cartKey, item.Name);
                        _logger.LogWarning($"Removed invalid product from cart: {productId}");
                    }
                }
                else
                {
                    _logger.LogWarning($"Failed to parse cart item - Name: {item.Name}, Value: {item.Value}");
                }
            }

            var summary = CalculateCartSummary(items);

            return new CartResponseDto
            {
                SessionId = sessionId,
                UserId = userId,
                IsAuthenticated = userId.HasValue,
                Items = items,
                Summary = summary
            };
        }

        public async Task<CartItemDto> UpdateCartItemAsync(string sessionId, UpdateCartItemDto dto)
        {
            _logger.LogInformation($"UpdateCartItem called - SessionId: {sessionId}, ProductId: {dto.ProductId}, Quantity: {dto.Quantity}");

            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
                throw new ArgumentException("Sản phẩm không tồn tại");

            if (dto.Quantity > product.StockQuantity)
                throw new ArgumentException($"Số lượng yêu cầu ({dto.Quantity}) vượt quá số lượng trong kho ({product.StockQuantity})");

            var cartKey = GetCartKey(sessionId);

            // Check if item exists in cart
            var exists = await _redisDb.HashExistsAsync(cartKey, dto.ProductId.ToString());
            if (!exists)
                throw new ArgumentException("Sản phẩm không có trong giỏ hàng");

            // Update quantity
            await _redisDb.HashSetAsync(cartKey, dto.ProductId.ToString(), dto.Quantity);
            
            // Refresh expiry
            await _redisDb.KeyExpireAsync(cartKey, TimeSpan.FromHours(CartExpiryHours));

            _logger.LogInformation($"Updated product {dto.ProductId} quantity to {dto.Quantity} in cart {sessionId}");

            return MapToCartItemDto(product, dto.Quantity);
        }

        public async Task RemoveFromCartAsync(string sessionId, int productId)
        {
            var cartKey = GetCartKey(sessionId);
            var removed = await _redisDb.HashDeleteAsync(cartKey, productId.ToString());

            _logger.LogInformation($"Remove from cart - SessionId: {sessionId}, ProductId: {productId}, Removed: {removed}");
        }

        public async Task ClearCartAsync(string sessionId)
        {
            var cartKey = GetCartKey(sessionId);
            await _redisDb.KeyDeleteAsync(cartKey);

            _logger.LogInformation($"Cleared cart {sessionId}");
        }

        public async Task<int> GetCartItemCountAsync(string sessionId)
        {
            var cartKey = GetCartKey(sessionId);
            var cartItems = await _redisDb.HashGetAllAsync(cartKey);

            var totalCount = cartItems.Sum(item => int.TryParse(item.Value, out int quantity) ? quantity : 0);
            
            _logger.LogInformation($"Cart item count for {sessionId}: {totalCount}");
            
            return totalCount;
        }

        private string GetCartKey(string sessionId)
        {
            return $"cart:{sessionId}";
        }

        private CartItemDto MapToCartItemDto(Data.Entities.Product product, int quantity)
        {
            var salePrice = product.SalePrice ?? product.Price;
            var originalPrice = product.SalePrice.HasValue ? product.Price : (decimal?)null;

            return new CartItemDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductSKU = product.SKU,
                Price = salePrice,
                OriginalPrice = originalPrice,
                ProductImage = product.ProductImages?.FirstOrDefault(img => img.IsPrimary)?.ImageUrl,
                Quantity = quantity,
                StockQuantity = product.StockQuantity,
                TotalPrice = salePrice * quantity,
                IsActive = product.IsActive
            };
        }

        private CartSummaryDto CalculateCartSummary(List<CartItemDto> items)
        {
            var subtotal = items.Sum(item => item.TotalPrice);
            var totalItems = items.Sum(item => item.Quantity);
            var uniqueItems = items.Count;

            var shippingThreshold = 500000m;
            var shippingFee = subtotal >= shippingThreshold ? 0 : 30000;
            var total = subtotal + shippingFee;

            var amountForFreeShipping = subtotal < shippingThreshold 
                ? shippingThreshold - subtotal 
                : 0;

            return new CartSummaryDto
            {
                TotalItems = totalItems,
                UniqueItems = uniqueItems,
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                Total = total,
                FreeShippingEligible = subtotal >= shippingThreshold,
                AmountForFreeShipping = amountForFreeShipping
            };
        }
    }
    