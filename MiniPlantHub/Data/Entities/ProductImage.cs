using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPlantHub.Data.Entities;

public class ProductImage
{
    [Key]
    public int Id { get; set; }

    // Foreign key to Product
    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }

    [Required]
    [StringLength(500)]
    public string ImageUrl { get; set; }

    [StringLength(200)]
    public string AltText { get; set; }

    public bool IsPrimary { get; set; } = false;

    public int SortOrder { get; set; } = 0;
}
