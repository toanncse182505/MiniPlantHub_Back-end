using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniPlantHub.Data.Entities;

public class ProductAttribute
{
    [Key]
    public int Id { get; set; }

    // Foreign key to Product
    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }

    [Required]
    [StringLength(100)]
    public string AttributeName { get; set; } // "Kích thước", "Màu sắc", "Loại đất"

    [Required]
    [StringLength(200)]
    public string AttributeValue { get; set; } // "Lớn", "Xanh", "Đất pha trộn"

    [StringLength(50)]
    public string Unit { get; set; } // "cm", "ml", "kg"
}
