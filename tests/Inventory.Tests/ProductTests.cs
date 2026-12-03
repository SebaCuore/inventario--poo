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

    private static readonly DateOnly Hoy = new(2026, 12, 1);

    [Fact]
    public void Vender_ConStockSuficiente_RestaElStock()
    {
        var producto = new Producto("Leche", 1500m, 10);

        producto.Vender(3, Hoy);

        Assert.Equal(7, producto.Stock);
    }

    [Fact]
    public void Vender_TodoElStock_LoDejaEnCero()
    {
        var producto = new Producto("Leche", 1500m, 10);

        producto.Vender(10, Hoy);

        Assert.Equal(0, producto.Stock);
    }

    [Fact]
    public void Vender_MasQueElStock_LanzaInvalidOperationExceptionYNoCambiaElStock()
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.Throws<InvalidOperationException>(() => producto.Vender(11, Hoy));
        Assert.Equal(10, producto.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Vender_CantidadNoPositiva_LanzaArgumentOutOfRangeException(int cantidad)
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => producto.Vender(cantidad, Hoy));
    }

    [Fact]
    public void Reponer_SumaElStock()
    {
        var producto = new Producto("Leche", 1500m, 10);

        producto.Reponer(5);

        Assert.Equal(15, producto.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Reponer_CantidadNoPositiva_LanzaArgumentOutOfRangeException(int cantidad)
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => producto.Reponer(cantidad));
    }

    [Fact]
    public void PuedeVenderse_ProductoComun_SiempreEsTrue()
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.True(producto.PuedeVenderse(Hoy));
    }

    [Fact]
    public void PrecioDeVenta_ProductoComun_EsSuPrecio()
    {
        var producto = new Producto("Leche", 1500m, 10);

        Assert.Equal(1500m, producto.PrecioDeVenta(Hoy));
    }

}