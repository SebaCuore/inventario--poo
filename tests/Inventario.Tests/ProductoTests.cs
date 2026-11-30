using Inventario.Core;

namespace Inventario.Tests;

public class ProductoTests
{
    [Fact]
    public void Constructor_ConDatosValidos_GuardaLosDatos()
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.Equal("Leche", producto.Nombre);
        Assert.Equal(1500m, producto.Precio);
        Assert.Equal(10, producto.Stock);
    }

    [Fact]
    public void Constructor_NombreConEspacios_LosQuita()
    {
        var producto = new Producto("  Leche  ", 1500m, 10);

        Assert.Equal("Leche", producto.Nombre);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NombreVacio_LanzaArgumentException(string nombre)
    {
        Assert.Throws<ArgumentException>(() => new Producto(nombre, 1500m, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_PrecioNoPositivo_LanzaArgumentOutOfRangeException(int precio)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Producto("Leche", precio, 10));
    }

    [Fact]
    public void Constructor_StockNegativo_LanzaArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Producto("Leche", 1500m, -1));
    }
}