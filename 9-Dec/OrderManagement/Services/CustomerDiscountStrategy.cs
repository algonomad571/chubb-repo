namespace OrderManagement.Services;

internal interface ICustomerDiscountStrategy
{
    string CustomerType { get; }
    decimal CustomerDiscountPercent { get; }
    decimal CalculateDiscountPercent(decimal customDiscountPercent);
}

internal abstract class CustomerDiscountStrategy : ICustomerDiscountStrategy
{
    public abstract string CustomerType { get; }
    public abstract decimal CustomerDiscountPercent { get; }

    public decimal CalculateDiscountPercent(decimal customDiscountPercent) =>
        Math.Min(100m, CustomerDiscountPercent + customDiscountPercent);
}

internal sealed class RegularCustomerDiscount : CustomerDiscountStrategy
{
    public override string CustomerType => "Regular";
    public override decimal CustomerDiscountPercent => 0m;
}

internal sealed class PremiumCustomerDiscount : CustomerDiscountStrategy
{
    public override string CustomerType => "Premium";
    public override decimal CustomerDiscountPercent => 10m;
}

internal sealed class CorporateCustomerDiscount : CustomerDiscountStrategy
{
    public override string CustomerType => "Corporate";
    public override decimal CustomerDiscountPercent => 15m;
}
