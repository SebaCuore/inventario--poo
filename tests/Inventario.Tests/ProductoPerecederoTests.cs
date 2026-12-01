using Inventario.Core;

namespace Inventario.Tests;

public class ProductoPerecederoTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 1);

    private static ProductoPerecedero CrearYogur(DateOnly vencimiento) =>
        new("Yogur", 1500m, 10, vencimiento);

    [Fact]
    public void Constructor_GuardaElVencimiento()
    {
        var yogur = CrearYogur(new DateOnly(2026, 12, 10));

        Assert.Equal(new DateOnly(2026, 12, 10), yogur.Vencimiento);
    }

    [Fact]
    public void Constructor_PrecioInvalido_LanzaArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductoPerecedero("Yogur", 0m, 10, Hoy));
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public void PuedeVenderse_SegunDiasHastaVencer(int diasHastaVencer, bool esperado)
    {
        var yogur = CrearYogur(Hoy.AddDays(diasHastaVencer));

        Assert.Equal(esperado, yogur.PuedeVenderse(Hoy));
    }

    [Fact]
    public void Vender_Vencido_LanzaInvalidOperationExceptionYNoCambiaElStock()
    {
        var yogur = CrearYogur(Hoy.AddDays(-1));

        Assert.Throws<InvalidOperationException>(() => yogur.Vender(1, Hoy));
        Assert.Equal(10, yogur.Stock);
    }

    [Theory]
    [InlineData(4, 1500)]
    [InlineData(3, 1050)]
    [InlineData(0, 1050)]
    public void PrecioDeVenta_SegunDiasHastaVencer(int diasHastaVencer, int precioEsperado)
    {
        var yogur = CrearYogur(Hoy.AddDays(diasHastaVencer));

        Assert.Equal((decimal)precioEsperado, yogur.PrecioDeVenta(Hoy));
    }

    [Fact]
    public void GuardadoComoProducto_UsaLasReglasDelPerecedero()
    {
        Producto producto = CrearYogur(Hoy.AddDays(-1));

        Assert.False(producto.PuedeVenderse(Hoy));
    }
}