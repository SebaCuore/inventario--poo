namespace Inventory.Core;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> products = new();

    public async Task AddAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (await FindByNameAsync(product.Name) != null)
        {
            throw new InvalidOperationException($"A product named \"{product.Name}\" already exists.");
        }

        products.Add(product);
    }

    public Task<Product?> FindByNameAsync(string name) => Task.FromResult(Find(name));

    private Product? Find(string name)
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

    public Task<IReadOnlyList<Product>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<Product>>(products.AsReadOnly());
    }

    // Products are shared by reference, so there is nothing to persist.
    public Task UpdateAsync(Product product) => Task.CompletedTask;

    public async Task<bool> RemoveAsync(string name)
    {
        Product? product = await FindByNameAsync(name);

        if (product == null)
        {
            return false;
        }

        products.Remove(product);
        return true;
    }
}
