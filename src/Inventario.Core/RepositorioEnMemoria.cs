namespace Inventario.Core;

public class RepositorioEnMemoria : IRepositorioProductos
{
    private readonly List<Producto> productos = new();

    public void Agregar(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        if (BuscarPorNombre(producto.Nombre) != null)
        {
            throw new InvalidOperationException($"Ya existe un producto llamado \"{producto.Nombre}\".");
        }

        productos.Add(producto);
    }

    public Producto? BuscarPorNombre(string nombre)
    {
        foreach (Producto producto in productos)
        {
            if (string.Equals(producto.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
            {
                return producto;
            }
        }

        return null;
    }

    public IReadOnlyList<Producto> ObtenerTodos()
    {
        return productos.AsReadOnly();
    }

    public bool Eliminar(string nombre)
    {
        Producto? producto = BuscarPorNombre(nombre);

        if (producto == null)
        {
            return false;
        }

        productos.Remove(producto);
        return true;
    }
}