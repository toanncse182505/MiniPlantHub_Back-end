using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs;

public class CreateProductAttributeDto
{
    [Required(ErrorMessage = "Tên thuộc tính là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên thuộc tính không được vượt quá 100 ký tự")]
    public string AttributeName { get; set; }

    [Required(ErrorMessage = "Giá trị thuộc tính là bắt buộc")]
    [StringLength(200, ErrorMessage = "Giá trị thuộc tính không được vượt quá 200 ký tự")]
    public string AttributeValue { get; set; }

    [StringLength(50, ErrorMessage = "Đơn vị không được vượt quá 50 ký tự")]
    public string Unit { get; set; }
}