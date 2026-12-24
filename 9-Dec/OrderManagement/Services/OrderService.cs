using OrderManagement.Models;

namespace OrderManagement.Services;

internal class OrderService
{
    private readonly List<Order> orders = new();
    private readonly IOrderPricing pricing;
    private readonly IOrderStatusPolicy statusPolicy;
    private long nextOrderId = 1;

    public OrderService(IOrderPricing pricing, IOrderStatusPolicy statusPolicy)
    {
        ArgumentNullException.ThrowIfNull(pricing);
        ArgumentNullException.ThrowIfNull(statusPolicy);
        this.pricing = pricing;
        this.statusPolicy = statusPolicy;
        Orders = orders.AsReadOnly();
    }

    public IReadOnlyList<Order> Orders { get; }
    public bool HasAvailableOrderId => nextOrderId <= int.MaxValue;

    public Order? FindOrder(int id) => orders.Find(order => order.OrderID == id);

    public bool TryCreateOrder(string customerName, string productName, int quantity,
        decimal unitPrice, decimal customDiscountPercent, ICustomerDiscountStrategy discountStrategy, out Order order)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        if (customDiscountPercent < 0 || customDiscountPercent > 100)
            throw new ArgumentOutOfRangeException(nameof(customDiscountPercent));
        ArgumentNullException.ThrowIfNull(discountStrategy);
        if (!HasAvailableOrderId)
            throw new InvalidOperationException("No more order IDs are available.");

        decimal combinedDiscountPercent = discountStrategy.CalculateDiscountPercent(customDiscountPercent);
        var amounts = pricing.Calculate(quantity, unitPrice, combinedDiscountPercent);
        order = new Order
        {
            OrderID = (int)nextOrderId++,
            CustomerName = customerName,
            ProductName = productName,
            Quantity = quantity,
            UnitPrice = unitPrice,
            CustomerType = discountStrategy.CustomerType,
            CustomerDiscountPercent = discountStrategy.CustomerDiscountPercent,
            CustomDiscountPercent = customDiscountPercent,
            DiscountPercent = combinedDiscountPercent,
            Subtotal = amounts.Subtotal,
            DiscountAmount = amounts.DiscountAmount,
            Total = amounts.Total,
            Status = OrderStatus.Pending
        };
        if (FindOrder(order.OrderID) is not null)
            return false;

        orders.Add(order);
        return true;
    }

    public bool TryUpdateStatus(Order order, OrderStatus newStatus)
    {
        bool canTransition = statusPolicy.CanTransition(order.Status, newStatus);
        if (!orders.Contains(order))
            throw new ArgumentException("Order does not belong to this service.", nameof(order));
        if (!canTransition)
            return false;

        order.Status = newStatus;
        return true;
    }
}
