using OrderManagement.Models;

namespace OrderManagement.Services;

internal interface IOrderStatusPolicy
{
    bool CanTransition(OrderStatus currentStatus, OrderStatus newStatus);
}

internal sealed class PendingOrderStatusPolicy : IOrderStatusPolicy
{
    public bool CanTransition(OrderStatus currentStatus, OrderStatus newStatus)
    {
        if (newStatus is not (OrderStatus.Completed or OrderStatus.Cancelled))
            throw new ArgumentOutOfRangeException(nameof(newStatus));
        return currentStatus == OrderStatus.Pending;
    }
}
