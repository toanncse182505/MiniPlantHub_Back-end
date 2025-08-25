using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs.RequestDtos.Orders;

public class CreateOrderFromCartDto
{
    [Required(ErrorMessage = "Địa chỉ giao hàng là bắt buộc")]
    [StringLength(1000)]
    public string ShippingAddress { get; set; }

    [StringLength(500)]
    public string CustomerNotes { get; set; }
}