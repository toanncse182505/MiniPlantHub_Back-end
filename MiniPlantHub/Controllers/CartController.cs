using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniPlantHub.Data.DTOs.RequestDtos.Carts;
using MiniPlantHub.Repositories.Users;
using MiniPlantHub.Services.Carts;
using StackExchange.Redis;

namespace MiniPlantHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //
    //[Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CartController> _logger;

        public CartController(
            ICartService cartService,
            IUserRepository userRepository,
            ILogger<CartController> logger)
        {
            _cartService = cartService;
            _userRepository = userRepository;
            _logger = logger;
        }

        private async Task<string> GetSessionIdAsync()
        {
            // 1. Nếu user đã đăng nhập - lấy từ database
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int userIdInt = int.Parse(userId);
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await _userRepository.GetByIdAsync(userIdInt);
                    if (user == null)
                    {
                        throw new UnauthorizedAccessException("User not found");
                    }

                    // Nếu user chưa có SessionId -> tạo mới và lưu
                    if (string.IsNullOrEmpty(user.SessionId))
                    {
                        user.SessionId = $"user_{Guid.NewGuid()}";
                        await _userRepository.UpdateAsync(user);
                        _logger.LogInformation($"Generated new SessionId for user {userId}: {user.SessionId}");
                    }
                    else
                    {
                        _logger.LogInformation($"Using stored SessionId for user {userId}: {user.SessionId}");
                    }

                    return user.SessionId;
                }
            }

            // 2. Nếu chưa đăng nhập - lấy từ header/cookie cho guest
            var headerSessionId = HttpContext.Request.Headers["X-Session-Id"].FirstOrDefault();
            if (!string.IsNullOrEmpty(headerSessionId))
            {
                _logger.LogInformation($"Guest user - Using header SessionId: {headerSessionId}");
                return headerSessionId;
            }

            var cookieSessionId = HttpContext.Request.Cookies["X-Session-Id"];
            if (!string.IsNullOrEmpty(cookieSessionId))
            {
                _logger.LogInformation($"Guest user - Using cookie SessionId: {cookieSessionId}");
                return cookieSessionId;
            }

            // 3. Tạo SessionId mới cho guest
            var newSessionId = $"guest_{Guid.NewGuid()}";
            
            HttpContext.Response.Cookies.Append("X-Session-Id", newSessionId, new CookieOptions
            {
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
            
            HttpContext.Response.Headers.Add("X-Session-Id", newSessionId);
            
            _logger.LogInformation($"Created new guest SessionId: {newSessionId}");
            return newSessionId;
        }

        private int? GetUserIdOrNull()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }
            }
            return null;
        }

        // POST: api/Cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var sessionId = await GetSessionIdAsync();
                var userId = GetUserIdOrNull();

                _logger.LogInformation($"AddToCart - SessionId: {sessionId}, UserId: {userId}");

                var cartItem = await _cartService.AddToCartAsync(sessionId, dto);
                
                return Ok(new { 
                    message = "Sản phẩm đã được thêm vào giỏ hàng",
                    cartItem = cartItem,
                    sessionId = sessionId,
                    success = true
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message, success = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddToCart error");
                return StatusCode(500, new { error = "Lỗi khi thêm sản phẩm vào giỏ hàng", success = false });
            }
        }

        // GET: api/Cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var sessionId = await GetSessionIdAsync();
                var userId = GetUserIdOrNull();
                
                _logger.LogInformation($"GetCart - SessionId: {sessionId}, UserId: {userId}");
                
                var cart = await _cartService.GetCartAsync(sessionId, userId);
                
                return Ok(cart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCart error");
                return StatusCode(500, new { error = "Lỗi khi lấy giỏ hàng", success = false });
            }
        }

        // PUT: api/Cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var sessionId = await GetSessionIdAsync();
                var cartItem = await _cartService.UpdateCartItemAsync(sessionId, dto);
                
                return Ok(new { 
                    message = "Giỏ hàng đã được cập nhật",
                    cartItem = cartItem,
                    sessionId = sessionId,
                    success = true
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message, success = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateCartItem error");
                return StatusCode(500, new { error = "Lỗ khi cập nhật giỏ hàng", success = false });
            }
        }

        // DELETE: api/Cart/remove/{productId}
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            try
            {
                var sessionId = await GetSessionIdAsync();
                await _cartService.RemoveFromCartAsync(sessionId, productId);
                
                return Ok(new { 
                    message = "Sản phẩm đã được xóa khỏi giỏ hàng",
                    sessionId = sessionId,
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RemoveFromCart error");
                return StatusCode(500, new { error = "Lỗi khi xóa sản phẩm khỏi giỏ hàng", success = false });
            }
        }

        // DELETE: api/Cart/clear
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var sessionId = await GetSessionIdAsync();
                await _cartService.ClearCartAsync(sessionId);
                
                return Ok(new { 
                    message = "Giỏ hàng đã được xóa",
                    sessionId = sessionId,
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ClearCart error");
                return StatusCode(500, new { error = "Lỗi khi xóa giỏ hàng", success = false });
            }
        }

        // GET: api/Cart/count
        [HttpGet("count")]
        public async Task<IActionResult> GetCartItemCount()
        {
            try
            {
                var sessionId = await GetSessionIdAsync();
                var count = await _cartService.GetCartItemCountAsync(sessionId);
                
                return Ok(new { 
                    count = count,
                    sessionId = sessionId,
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCartItemCount error");
                return StatusCode(500, new { error = "Lỗi khi đếm số lượng sản phẩm trong giỏ hàng", success = false });
            }
        }
    }
}
