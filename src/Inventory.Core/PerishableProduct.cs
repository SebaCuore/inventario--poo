namespace Inventario.Core;

public class ProductoPerecedero : Producto
{
    private const int DiasParaDescuento = 3;
    private const decimal FactorDescuento = 0.7m;

    public DateOnly Vencimiento { get; }

    public ProductoPerecedero(string nombre, decimal precio, int stock, DateOnly vencimiento)
        : base(nombre, precio, stock)
    {
        Vencimiento = vencimiento;
    }

    public override bool PuedeVenderse(DateOnly hoy)
    {
        return hoy <= Vencimiento;
    }

    public override decimal PrecioDeVenta(DateOnly hoy)
    {
        int diasHastaVencer = Vencimiento.DayNumber - hoy.DayNumber;

        if (diasHastaVencer <= DiasParaDescuento)
        {
            return Precio * FactorDescuento;
        }

        return Precio;
    }
}