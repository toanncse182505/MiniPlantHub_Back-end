using MiniPlantHub.Data.DTOs.RequestDtos.Orders;
using MiniPlantHub.Data.DTOs.ResponseDtos.Orders;

namespace MiniPlantHub.Services.Orders;

public interface IOrderService
{
    // Tạo order trực tiếp từ danh sách sản phẩm (Order Now)
    Task<OrderResponseDto> CreateOrderFromItemsAsync(int userId, CreateOrderFromItemsDto dto);
        
    // Tạo order từ giỏ hàng hiện có
    Task<OrderResponseDto> CreateOrderFromCartAsync(int userId, string sessionId, CreateOrderFromCartDto dto);
        
    // Các method khác giữ nguyên
    Task<OrderResponseDto> GetOrderByIdAsync(int orderId, int userId);
    Task<IEnumerable<OrderResponseDto>> GetOrdersByUserAsync(int userId);
    Task<OrderResponseDto> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);
    Task<bool> CancelOrderAsync(int orderId, int userId);
}