using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs.RequestDtos.Orders;

public class CreateOrderFromItemsDto
{
    [Required(ErrorMessage = "Danh sách sản phẩm là bắt buộc")]
    public List<OrderItemDto> Items { get; set; } = new();

    [Required(ErrorMessage = "Địa chỉ giao hàng là bắt buộc")]
    [StringLength(1000)]
    public string ShippingAddress { get; set; }

    [StringLength(500)]
    public string CustomerNotes { get; set; }
}