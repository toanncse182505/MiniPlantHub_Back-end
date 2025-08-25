using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Data.Entities;

public class Review
{
    [Key]
    public int Id { get; set; }

    // Foreign key to Product
    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }

    // Foreign key to User
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } // 1-5 stars

    [StringLength(1000)]
    public string Comment { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public bool IsApproved { get; set; } = false;
}
