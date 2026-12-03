using Inventory.Core;

namespace Inventory.Tests;

public class PerishableProductTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    private static PerishableProduct CreateYogurt(DateOnly expirationDate) =>
        new("Yogurt", 1500m, 10, expirationDate);

    [Fact]
    public void Constructor_StoresExpirationDate()
    {
        var yogurt = CreateYogurt(new DateOnly(2026, 12, 10));

        Assert.Equal(new DateOnly(2026, 12, 10), yogurt.ExpirationDate);
    }

    [Fact]
    public void Constructor_InvalidPrice_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerishableProduct("Yogurt", 0m, 10, Today));
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public void CanBeSold_DependsOnDaysUntilExpiration(int daysUntilExpiration, bool expected)
    {
        var yogurt = CreateYogurt(Today.AddDays(daysUntilExpiration));

        Assert.Equal(expected, yogurt.CanBeSold(Today));
    }

    [Fact]
    public void Sell_Expired_ThrowsInvalidOperationExceptionAndKeepsStock()
    {
        var yogurt = CreateYogurt(Today.AddDays(-1));

        Assert.Throws<InvalidOperationException>(() => yogurt.Sell(1, Today));
        Assert.Equal(10, yogurt.Stock);
    }

    [Theory]
    [InlineData(4, 1500)]
    [InlineData(3, 1050)]
    [InlineData(0, 1050)]
    public void SalePrice_DependsOnDaysUntilExpiration(int daysUntilExpiration, int expectedPrice)
    {
        var yogurt = CreateYogurt(Today.AddDays(daysUntilExpiration));

        Assert.Equal((decimal)expectedPrice, yogurt.SalePrice(Today));
    }

    [Fact]
    public void StoredAsProduct_UsesPerishableRules()
    {
        Product product = CreateYogurt(Today.AddDays(-1));

        Assert.False(product.CanBeSold(Today));
    }
}
