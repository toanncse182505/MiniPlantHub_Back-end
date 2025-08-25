using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs;

public class CreateProductImageDto
{
    [Required(ErrorMessage = "URL hình ảnh là bắt buộc")]
    [StringLength(500, ErrorMessage = "URL hình ảnh không được vượt quá 500 ký tự")]
    [Url(ErrorMessage = "URL hình ảnh không đúng định dạng")]
    public string ImageUrl { get; set; }

    [StringLength(200, ErrorMessage = "Alt text không được vượt quá 200 ký tự")]
    public string AltText { get; set; }

    public bool IsPrimary { get; set; } = false;

    public int SortOrder { get; set; } = 0;
}