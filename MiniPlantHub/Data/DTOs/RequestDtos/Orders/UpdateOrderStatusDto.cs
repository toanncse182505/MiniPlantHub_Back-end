using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs.RequestDtos.Orders;

public class UpdateOrderStatusDto
{
    [Required]
    public string OrderStatus { get; set; }
        
    public string CustomerNotes { get; set; }
}