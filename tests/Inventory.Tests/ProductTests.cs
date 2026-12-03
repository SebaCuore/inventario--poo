using Inventory.Core;

namespace Inventory.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_StoresData()
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.Equal("Milk", product.Name);
        Assert.Equal(1500m, product.Price);
        Assert.Equal(10, product.Stock);
    }

    [Fact]
    public void Constructor_NameWithSpaces_TrimsThem()
    {
        var product = new Product("  Milk  ", 1500m, 10);

        Assert.Equal("Milk", product.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => new Product(name, 1500m, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositivePrice_ThrowsArgumentOutOfRangeException(int price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Milk", price, 10));
    }

    [Fact]
    public void Constructor_NegativeStock_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Milk", 1500m, -1));
    }

    private static readonly DateOnly Today = new(2026, 12, 1);

    [Fact]
    public void Sell_WithEnoughStock_SubtractsStock()
    {
        var product = new Product("Milk", 1500m, 10);

        product.Sell(3, Today);

        Assert.Equal(7, product.Stock);
    }

    [Fact]
    public void Sell_AllStock_LeavesZero()
    {
        var product = new Product("Milk", 1500m, 10);

        product.Sell(10, Today);

        Assert.Equal(0, product.Stock);
    }

    [Fact]
    public void Sell_MoreThanStock_ThrowsInvalidOperationExceptionAndKeepsStock()
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.Throws<InvalidOperationException>(() => product.Sell(11, Today));
        Assert.Equal(10, product.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Sell_NonPositiveQuantity_ThrowsArgumentOutOfRangeException(int quantity)
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => product.Sell(quantity, Today));
    }

    [Fact]
    public void Restock_AddsToStock()
    {
        var product = new Product("Milk", 1500m, 10);

        product.Restock(5);

        Assert.Equal(15, product.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Restock_NonPositiveQuantity_ThrowsArgumentOutOfRangeException(int quantity)
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => product.Restock(quantity));
    }

    [Fact]
    public void CanBeSold_RegularProduct_IsAlwaysTrue()
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.True(product.CanBeSold(Today));
    }

    [Fact]
    public void SalePrice_RegularProduct_IsItsPrice()
    {
        var product = new Product("Milk", 1500m, 10);

        Assert.Equal(1500m, product.SalePrice(Today));
    }

}
