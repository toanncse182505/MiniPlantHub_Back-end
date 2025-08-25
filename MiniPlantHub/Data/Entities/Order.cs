using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Data.Entities;

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string OrderNumber { get; set; }

    // Foreign key to User
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    // Pricing breakdown
    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingFee { get; set; } = 30000; // Default shipping fee

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(20)]
    public string OrderStatus { get; set; } = "Pending"; // Pending, Confirmed, Processing, Shipped, Delivered, Cancelled

    [Required]
    [StringLength(1000)]
    public string ShippingAddress { get; set; }

    [StringLength(500)]
    public string CustomerNotes { get; set; }

    // Timestamps
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? ConfirmedDate { get; set; }

    public DateTime? ShippedDate { get; set; }

    public DateTime? DeliveredDate { get; set; }

    public DateTime? CancelledDate { get; set; }

    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}