using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs.RequestDtos.Orders;

public class OrderItemDto
{
    [Required] public int ProductId { get; set; }

    [Required]
    [Range(1, 100, ErrorMessage = "Số lượng phải từ 1 đến 100")]
    public int Quantity { get; set; }
}
