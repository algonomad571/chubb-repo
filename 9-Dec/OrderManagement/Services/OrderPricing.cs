namespace OrderManagement.Services;

internal interface IOrderPricing
{
    (decimal Subtotal, decimal DiscountAmount, decimal Total) Calculate(
        int quantity, decimal unitPrice, decimal discountPercent);
}

internal sealed class PercentageOrderPricing : IOrderPricing
{
    public (decimal Subtotal, decimal DiscountAmount, decimal Total) Calculate(
        int quantity, decimal unitPrice, decimal discountPercent)
    {
        // Round each monetary amount to two decimals, with midpoints away from zero.
        decimal subtotal = decimal.Round(unitPrice * quantity, 2, MidpointRounding.AwayFromZero);
        decimal discountAmount = decimal.Round(subtotal * (discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
        return (subtotal, discountAmount, subtotal - discountAmount);
    }
}
