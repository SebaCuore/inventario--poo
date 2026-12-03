namespace Inventory.Core;

public class PerishableProduct : Product
{
    private const int DiscountThresholdDays = 3;
    private const decimal DiscountFactor = 0.7m;

    public DateOnly ExpirationDate { get; }

    public PerishableProduct(string name, decimal price, int stock, DateOnly expirationDate)
        : base(name, price, stock)
    {
        ExpirationDate = expirationDate;
    }

    public override bool CanBeSold(DateOnly today)
    {
        return today <= ExpirationDate;
    }

    public override decimal SalePrice(DateOnly today)
    {
        int daysUntilExpiration = ExpirationDate.DayNumber - today.DayNumber;

        if (daysUntilExpiration <= DiscountThresholdDays)
        {
            return Price * DiscountFactor;
        }

        return Price;
    }
}
