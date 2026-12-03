using Inventario.Core;

namespace Inventario.Tests;

public class RepositorioEnMemoriaTests
{
    private readonly IRepositorioProductos repositorio = new RepositorioEnMemoria();

    [Fact]
    public void ObtenerTodos_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.Empty(repositorio.ObtenerTodos());
    }

    [Fact]
    public void Agregar_ProductoNuevo_LoGuarda()
    {
        var leche = new Producto("Leche", 1500m, 10);

        repositorio.Agregar(leche);

        Assert.Same(leche, Assert.Single(repositorio.ObtenerTodos()));
    }

    [Fact]
    public void Agregar_NombreRepetidoSinImportarMayusculas_LanzaInvalidOperationException()
    {
        repositorio.Agregar(new Producto("Leche", 1500m, 10));

        Assert.Throws<InvalidOperationException>(() => repositorio.Agregar(new Producto("leche", 900m, 5)));
        Assert.Single(repositorio.ObtenerTodos());
    }

    [Fact]
    public void Agregar_Null_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => repositorio.Agregar(null!));
    }

    [Fact]
    public void BuscarPorNombre_ExistenteSinImportarMayusculas_LoDevuelve()
    {
        var leche = new Producto("Leche", 1500m, 10);
        repositorio.Agregar(leche);

        Assert.Same(leche, repositorio.BuscarPorNombre("LECHE"));
    }

    [Fact]
    public void BuscarPorNombre_Inexistente_DevuelveNull()
    {
        Assert.Null(repositorio.BuscarPorNombre("Leche"));
    }

        [Fact]
    public void Eliminar_Existente_DevuelveTrueYLoQuita()
    {
        repositorio.Agregar(new Producto("Leche", 1500m, 10));

        bool eliminado = repositorio.Eliminar("Leche");

        Assert.True(eliminado);
        Assert.Empty(repositorio.ObtenerTodos());
    }

    [Fact]
    public void Eliminar_Inexistente_DevuelveFalse()
    {
        repositorio.Agregar(new Producto("Pan", 800m, 20));

        bool eliminado = repositorio.Eliminar("Leche");

        Assert.False(eliminado);
        Assert.NotNull(repositorio.BuscarPorNombre("Pan"));
    }
}