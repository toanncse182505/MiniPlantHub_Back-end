namespace MiniPlantHub.Data.DTOs.ResponseDtos.Carts;

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? ProductImage { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal TotalPrice { get; set; }
    public bool IsActive { get; set; }
}