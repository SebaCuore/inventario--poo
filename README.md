# Inventario con POO y pruebas

Aplicación de consola en C# para gestionar el inventario de un comercio: productos comunes y perecederos, ventas, reposiciones y reglas de vencimiento.

Proyecto de práctica para consolidar programación orientada a objetos, las bases de C# y las pruebas unitarias con xUnit.

## Funcionalidades
- Agregar productos comunes o perecederos, sin nombres repetidos.
- Registrar ventas y reposiciones de stock.
- Ver todos los productos con su precio del día y su estado.
- Eliminar productos.

## Reglas de negocio
- El nombre no puede estar vacío, el precio tiene que ser mayor que 0 y el stock no puede ser negativo.
- No se puede vender más de lo que hay en stock.
- Un producto perecedero vencido no se puede vender.
- Un producto perecedero que vence en 3 días o menos se vende con 30 % de descuento.

## Estructura
| Proyecto | Contenido |
| --- | --- |
| `src/Inventario.Core` | Clases y reglas: `Producto`, `ProductoPerecedero`, `IRepositorioProductos`, `RepositorioEnMemoria` |
| `src/Inventario.Consola` | Menú de consola y lectura validada de datos |
| `tests/Inventario.Tests` | Pruebas unitarias con xUnit |

## Requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Cómo usarlo
```bash
dotnet run --project src/Inventario.Consola
```

## Cómo correr las pruebas
```bash
dotnet test
```

## Decisiones de diseño
- **Polimorfismo para las reglas de vencimiento:** `ProductoPerecedero` sobrescribe `PuedeVenderse` y `PrecioDeVenta`, y el resto del programa no distingue tipos.
- **La fecha se pasa como parámetro:** las reglas no leen el reloj, así las pruebas son deterministas. La consola es el único lugar que usa la fecha real.
- **Repositorio detrás de una interfaz:** se puede reemplazar el almacenamiento en memoria por otro (por ejemplo, un archivo JSON) sin tocar la consola.

## Limitaciones de la v1
Los datos se guardan en memoria y se pierden al cerrar el programa.