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
}