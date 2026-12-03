namespace Inventory.Core;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> products = new();

    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (FindByName(product.Name) != null)
        {
            throw new InvalidOperationException($"A product named \"{product.Name}\" already exists.");
        }

        products.Add(product);
    }

    public Product? FindByName(string name)
    {
        foreach (Product product in products)
        {
            if (string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return product;
            }
        }

        return null;
    }

    public IReadOnlyList<Product> GetAll()
    {
        return products.AsReadOnly();
    }

    public bool Remove(string name)
    {
        Product? product = FindByName(name);

        if (product == null)
        {
            return false;
        }

        products.Remove(product);
        return true;
    }
}
