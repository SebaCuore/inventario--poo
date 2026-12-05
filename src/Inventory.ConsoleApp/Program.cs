using System.Globalization;
using System.Text;
using Inventory.Core;

namespace Inventory.ConsoleApp;

class Program
{
    private static readonly IProductRepository repository = new JsonProductRepository("products.json");

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool exit = false;

        while (!exit)
        {
            ShowMenu();

            try
            {
                switch (ConsoleInput.ReadLine())
                {
                    case "1":
                        await AddProduct();
                        break;
                    case "2":
                        await UpdateStock();
                        break;
                    case "3":
                        await ShowProducts();
                        break;
                    case "4":
                        await RemoveProduct();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Choose a number from 1 to 5.");
                        break;
                }
            }
            catch (Exception error) when (error is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Storage error: {error.Message}");
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== INVENTORY MANAGEMENT ===");
        Console.WriteLine("1. Add product");
        Console.WriteLine("2. Update stock");
        Console.WriteLine("3. View all products");
        Console.WriteLine("4. Remove product");
        Console.WriteLine("5. Exit");
        Console.Write("Choose an option: ");
    }

    static async Task AddProduct()
    {
        string name = ConsoleInput.ReadText("Name: ");

        if (await repository.FindByNameAsync(name) != null)
        {
            Console.WriteLine($"A product named \"{name}\" already exists.");
            return;
        }

        decimal price = ConsoleInput.ReadDecimal("Price: ");
        int stock = ConsoleInput.ReadInteger("Initial stock: ", 0);

        Product product = ConsoleInput.ReadYesNo("Is it perishable?")
            ? new PerishableProduct(name, price, stock, ConsoleInput.ReadDate("Expiration date (dd/mm/yyyy): "))
            : new Product(name, price, stock);

        await repository.AddAsync(product);
        Console.WriteLine($"Product \"{product.Name}\" added.");
    }

    static async Task UpdateStock()
    {
        Product? product = await PromptForExistingProduct();
        if (product == null)
        {
            return;
        }

        Console.WriteLine($"Current stock of {product.Name}: {product.Stock}");
        Console.Write("1. Sale  2. Restock: ");

        switch (ConsoleInput.ReadLine())
        {
            case "1":
                await RegisterSale(product);
                break;
            case "2":
                await RegisterRestock(product);
                break;
            default:
                Console.WriteLine("Invalid type. Choose 1 or 2.");
                break;
        }
    }

    static async Task RegisterSale(Product product)
    {
        int quantity = ConsoleInput.ReadInteger("Quantity sold: ", 1);
        DateOnly today = Today;

        try
        {
            product.Sell(quantity, today);
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine(error.Message);
            return;
        }

        await repository.UpdateAsync(product);
        decimal unitPrice = product.SalePrice(today);
        Console.WriteLine($"Sale registered: {quantity} x ${unitPrice:N2} = ${unitPrice * quantity:N2}. Current stock: {product.Stock}");
    }

    static async Task RegisterRestock(Product product)
    {
        int quantity = ConsoleInput.ReadInteger("Quantity restocked: ", 1);

        product.Restock(quantity);
        await repository.UpdateAsync(product);
        Console.WriteLine($"Restock registered. Current stock: {product.Stock}");
    }

    static async Task ShowProducts()
    {
        IReadOnlyList<Product> products = await repository.GetAllAsync();

        if (products.Count == 0)
        {
            Console.WriteLine("The inventory is empty.");
            return;
        }

        DateOnly today = Today;
        Console.WriteLine();
        Console.WriteLine($"{"No.",-3} {"Name",-20} {"Price today",12} {"Stock",6} {"Expires",-10} Status");

        for (int i = 0; i < products.Count; i++)
        {
            Product product = products[i];
            string expires = product is PerishableProduct perishable
                ? perishable.ExpirationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : "-";

            Console.WriteLine($"{i + 1,-3} {product.Name,-20} {product.SalePrice(today),12:N2} {product.Stock,6} {expires,-10} {GetStatus(product, today)}");
        }
    }

    static string GetStatus(Product product, DateOnly today)
    {
        if (!product.CanBeSold(today))
        {
            return "EXPIRED";
        }

        if (product.SalePrice(today) < product.Price)
        {
            return "Discounted";
        }

        return "";
    }

    static async Task RemoveProduct()
    {
        string name = ConsoleInput.ReadText("Name of the product to remove: ");

        if (await repository.RemoveAsync(name))
        {
            Console.WriteLine($"Product \"{name}\" removed.");
        }
        else
        {
            Console.WriteLine($"There is no product named \"{name}\".");
        }
    }

    static async Task<Product?> PromptForExistingProduct()
    {
        string name = ConsoleInput.ReadText("Name of the product: ");
        Product? product = await repository.FindByNameAsync(name);

        if (product == null)
        {
            Console.WriteLine($"There is no product named \"{name}\".");
        }

        return product;
    }
}
