using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniPlantHub.Data.DTOs.RequestDtos.Orders;
using MiniPlantHub.Services.Orders;

namespace MiniPlantHub.Controllers;

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        //private int GetUserId()
        //{
            // TODO: Get from JWT token
        //    return 3;
        //}
        
        private int GetUserId()
        {
            Console.WriteLine($"User.Identity.IsAuthenticated: {User.Identity.IsAuthenticated}");
            Console.WriteLine($"Claims count: {User.Claims.Count()}");
    
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            Console.WriteLine($"NameIdentifier claim: {userIdClaim?.Value}");
    
            if (userIdClaim == null)
            {
                throw new UnauthorizedAccessException("Không tìm thấy User ID trong token");
            }
    
            return int.Parse(userIdClaim.Value);
        }




        private string GetSessionId()
        {
            return HttpContext.Request.Headers["X-Session-Id"].FirstOrDefault() ?? "guest-session";
        }

        // POST: api/Orders/buy-now - Tạo order trực tiếp từ sản phẩm (Order Now)
        [HttpPost("buy-now")]
        public async Task<IActionResult> CreateOrderFromItems([FromBody] CreateOrderFromItemsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetUserId();
                var order = await _orderService.CreateOrderFromItemsAsync(userId, dto);
                
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new
                {
                    message = "Đơn hàng đã được tạo thành công",
                    order = order
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi tạo đơn hàng: {ex.Message}");
            }
        }

        // POST: api/Orders - Tạo order từ cart hiện có
        [HttpPost]
        public async Task<IActionResult> CreateOrderFromCart([FromBody] CreateOrderFromCartDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();

                var order = await _orderService.CreateOrderFromCartAsync(userId, sessionId, dto);
                
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new
                {
                    message = "Đơn hàng đã được tạo thành công từ giỏ hàng",
                    order = order
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi tạo đơn hàng từ giỏ hàng: {ex.Message}");
            }
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var userId = GetUserId();
                var orders = await _orderService.GetOrdersByUserAsync(userId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy danh sách đơn hàng: {ex.Message}");
            }
        }

        // GET: api/Orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            try
            {
                var userId = GetUserId();
                var order = await _orderService.GetOrderByIdAsync(id, userId);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy thông tin đơn hàng: {ex.Message}");
            }
        }

        // PUT: api/Orders/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var order = await _orderService.UpdateOrderStatusAsync(id, dto);
                return Ok(new
                {
                    message = "Cập nhật trạng thái đơn hàng thành công",
                    order = order
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi cập nhật trạng thái: {ex.Message}");
            }
        }

        // DELETE: api/Orders/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            try
            {
                var userId = GetUserId();
                var result = await _orderService.CancelOrderAsync(id, userId);
                
                if (result)
                {
                    return Ok(new { message = "Đơn hàng đã được hủy thành công" });
                }
                
                return BadRequest("Không thể hủy đơn hàng");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi hủy đơn hàng: {ex.Message}");
            }
        }
    }