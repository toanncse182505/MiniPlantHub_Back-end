namespace MiniPlantHub.Data.DTOs.ResponseDtos.Carts;

public class CartResponseDto
{
    public string SessionId { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public bool IsAuthenticated { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public CartSummaryDto Summary { get; set; } = new();
}