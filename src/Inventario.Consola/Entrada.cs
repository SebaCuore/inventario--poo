using System.Globalization;

namespace Inventario.Consola;

static class Entrada
{
    public static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();

            if (texto != "")
            {
                return texto;
            }

            Console.WriteLine("El valor no puede estar vacío.");
        }
    }

    public static decimal LeerDecimal(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);

            if (decimal.TryParse(LeerLinea(), out decimal valor) && valor > 0)
            {
                return valor;
            }

            Console.WriteLine("Ingresá un número mayor que 0.");
        }
    }

    public static int LeerEntero(string mensaje, int minimo)
    {
        while (true)
        {
            Console.Write(mensaje);

            if (int.TryParse(LeerLinea(), out int valor) && valor >= minimo)
            {
                return valor;
            }

            Console.WriteLine($"Ingresá un número entero mayor o igual a {minimo}.");
        }
    }

    public static DateOnly LeerFecha(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);

            if (DateOnly.TryParseExact(LeerLinea(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly fecha))
            {
                return fecha;
            }

            Console.WriteLine("Ingresá una fecha con el formato dd/mm/aaaa, por ejemplo 15/12/2026.");
        }
    }

    public static bool LeerSiNo(string mensaje)
    {
        while (true)
        {
            Console.Write($"{mensaje} (s/n): ");
            string respuesta = LeerLinea().ToLowerInvariant();

            if (respuesta == "s")
            {
                return true;
            }

            if (respuesta == "n")
            {
                return false;
            }

            Console.WriteLine("Respondé s o n.");
        }
    }

    public static string LeerLinea()
    {
        return (Console.ReadLine() ?? "").Trim();
    }
}