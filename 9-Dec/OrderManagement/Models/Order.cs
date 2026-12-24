namespace OrderManagement.Models;

internal class Order
{
    public int OrderID { get; init; }
    public string CustomerName { get; init; } = "";
    public string ProductName { get; init; } = "";
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public string CustomerType { get; init; } = "";
    public decimal CustomerDiscountPercent { get; init; }
    public decimal CustomDiscountPercent { get; init; }
    public decimal DiscountPercent { get; init; }
    public decimal Subtotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal Total { get; init; }
    public OrderStatus Status { get; set; }
}
