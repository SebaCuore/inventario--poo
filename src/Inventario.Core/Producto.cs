namespace Inventario.Core;

public class Producto
{
    public string Nombre { get; }
    public decimal Precio { get; }
    public int Stock { get; private set; }

    public Producto(string nombre, decimal precio, int stock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precio);
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        Nombre = nombre.Trim();
        Precio = precio;
        Stock = stock;
    }

    public virtual bool PuedeVenderse(DateOnly hoy)
    {
        return true;   
    }

    public void Vender(int cantidad, DateOnly hoy)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        if (!PuedeVenderse(hoy))
        {
            throw new InvalidOperationException($"\"{Nombre}\" no se puede vender.");
        }

        if (cantidad > Stock)
        {
            throw new InvalidOperationException($"Stock insuficiente: hay {Stock} unidades de \"{Nombre}\".");
        }

        Stock -= cantidad;
    }

    public void Reponer(int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        Stock += cantidad;
    }

    public virtual decimal PrecioDeVenta(DateOnly hoy)
    {
        return Precio;
    }
}