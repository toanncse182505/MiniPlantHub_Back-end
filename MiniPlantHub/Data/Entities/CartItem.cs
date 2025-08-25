using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Data.Entities;

public class CartItem
{
    [Key]
    public int Id { get; set; }

    // Foreign key to User (nullable for guest users)
    public int? UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    [StringLength(100)]
    public string SessionId { get; set; } // For guest users

    // Foreign key to Product
    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
}