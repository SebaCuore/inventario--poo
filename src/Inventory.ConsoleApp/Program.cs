using System.Globalization;
using System.Text;
using Inventario.Core;

namespace Inventario.Consola;

class Program
{
    private static readonly IRepositorioProductos repositorio = new RepositorioEnMemoria();

    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool salir = false;

        while (!salir)
        {
            MostrarMenu();

            switch (Entrada.LeerLinea())
            {
                case "1":
                    AgregarProducto();
                    break;
                case "2":
                    ActualizarStock();
                    break;
                case "3":
                    MostrarProductos();
                    break;
                case "4":
                    EliminarProducto();
                    break;
                case "5":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción inválida. Elegí un número del 1 al 5.");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== GESTIÓN DE INVENTARIO ===");
        Console.WriteLine("1. Agregar producto");
        Console.WriteLine("2. Actualizar stock");
        Console.WriteLine("3. Ver todos los productos");
        Console.WriteLine("4. Eliminar producto");
        Console.WriteLine("5. Salir");
        Console.Write("Elegí una opción: ");
    }

    static void AgregarProducto()
    {
        string nombre = Entrada.LeerTexto("Nombre: ");

        if (repositorio.BuscarPorNombre(nombre) != null)
        {
            Console.WriteLine($"Ya existe un producto llamado \"{nombre}\".");
            return;
        }

        decimal precio = Entrada.LeerDecimal("Precio: ");
        int stock = Entrada.LeerEntero("Stock inicial: ", 0);

        Producto producto = Entrada.LeerSiNo("¿Es perecedero?")
            ? new ProductoPerecedero(nombre, precio, stock, Entrada.LeerFecha("Fecha de vencimiento (dd/mm/aaaa): "))
            : new Producto(nombre, precio, stock);

        repositorio.Agregar(producto);
        Console.WriteLine($"Producto \"{producto.Nombre}\" agregado.");
    }

    static void ActualizarStock()
    {
        Producto? producto = PedirProductoExistente();
        if (producto == null)
        {
            return;
        }

        Console.WriteLine($"Stock actual de {producto.Nombre}: {producto.Stock}");
        Console.Write("1. Venta  2. Reposición: ");

        switch (Entrada.LeerLinea())
        {
            case "1":
                RegistrarVenta(producto);
                break;
            case "2":
                RegistrarReposicion(producto);
                break;
            default:
                Console.WriteLine("Tipo inválido. Elegí 1 o 2.");
                break;
        }
    }

    static void RegistrarVenta(Producto producto)
    {
        int cantidad = Entrada.LeerEntero("Cantidad vendida: ", 1);
        DateOnly hoy = Hoy;

        try
        {
            producto.Vender(cantidad, hoy);
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine(error.Message);
            return;
        }

        decimal precioUnitario = producto.PrecioDeVenta(hoy);
        Console.WriteLine($"Venta registrada: {cantidad} x ${precioUnitario:N2} = ${precioUnitario * cantidad:N2}. Stock actual: {producto.Stock}");
    }

    static void RegistrarReposicion(Producto producto)
    {
        int cantidad = Entrada.LeerEntero("Cantidad repuesta: ", 1);

        producto.Reponer(cantidad);
        Console.WriteLine($"Reposición registrada. Stock actual: {producto.Stock}");
    }

    static void MostrarProductos()
    {
        IReadOnlyList<Producto> productos = repositorio.ObtenerTodos();

        if (productos.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        DateOnly hoy = Hoy;
        Console.WriteLine();
        Console.WriteLine($"{"N°",-3} {"Nombre",-20} {"Precio hoy",12} {"Stock",6} {"Vence",-10} Estado");

        for (int i = 0; i < productos.Count; i++)
        {
            Producto producto = productos[i];
            string vence = producto is ProductoPerecedero perecedero
                ? perecedero.Vencimiento.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : "-";

            Console.WriteLine($"{i + 1,-3} {producto.Nombre,-20} {producto.PrecioDeVenta(hoy),12:N2} {producto.Stock,6} {vence,-10} {Estado(producto, hoy)}");
        }
    }

    static string Estado(Producto producto, DateOnly hoy)
    {
        if (!producto.PuedeVenderse(hoy))
        {
            return "VENCIDO";
        }

        if (producto.PrecioDeVenta(hoy) < producto.Precio)
        {
            return "Con descuento";
        }

        return "";
    }

    static void EliminarProducto()
    {
        string nombre = Entrada.LeerTexto("Nombre del producto a eliminar: ");

        if (repositorio.Eliminar(nombre))
        {
            Console.WriteLine($"Producto \"{nombre}\" eliminado.");
        }
        else
        {
            Console.WriteLine($"No existe un producto llamado \"{nombre}\".");
        }
    }

    static Producto? PedirProductoExistente()
    {
        string nombre = Entrada.LeerTexto("Nombre del producto: ");
        Producto? producto = repositorio.BuscarPorNombre(nombre);

        if (producto == null)
        {
            Console.WriteLine($"No existe un producto llamado \"{nombre}\".");
        }

        return producto;
    }
}