namespace Inventario.Core;

public interface IRepositorioProductos
{
    void Agregar(Producto producto);
    Producto? BuscarPorNombre(string nombre);
    IReadOnlyList<Producto> ObtenerTodos();
    bool Eliminar(string nombre);
}