using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPlantHub.Data.Entities;

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    // Foreign key to Order
    [Required]
    public int OrderId { get; set; }

    [ForeignKey("OrderId")]
    public Order Order { get; set; }

    // Foreign key to Product
    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }

    [Required]
    [Range(1, 999)]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    // Snapshot fields để preserve data tại thời điểm order
    [Required]
    [StringLength(200)]
    public string ProductName { get; set; }

    [StringLength(50)]
    public string ProductSKU { get; set; }
}