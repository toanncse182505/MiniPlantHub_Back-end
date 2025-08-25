namespace MiniPlantHub.Data.DTOs.ResponseDtos.Carts;

public class CartSummaryDto
{
    public int TotalItems { get; set; }
    public int UniqueItems { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Total { get; set; }
    public bool FreeShippingEligible { get; set; }
    public decimal AmountForFreeShipping { get; set; }
}