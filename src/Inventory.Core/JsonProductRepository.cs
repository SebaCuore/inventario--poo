using System.Text.Json;

namespace Inventory.Core;

// shortcut: not thread-safe, and stock changes made via Product.Sell/Restock are only
// persisted on the next Add/Remove; add a Save step when callers need that.
public class JsonProductRepository : IProductRepository
{
    private readonly string path;
    private readonly InMemoryProductRepository inner = new();
    private bool loaded;

    // A null ExpirationDate means a regular product.
    private record ProductRecord(string Name, decimal Price, int Stock, DateOnly? ExpirationDate);

    public JsonProductRepository(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        this.path = path;
    }

    public async Task AddAsync(Product product)
    {
        await LoadAsync();
        await inner.AddAsync(product);
        await SaveAsync();
    }

    public async Task<Product?> FindByNameAsync(string name)
    {
        await LoadAsync();
        return await inner.FindByNameAsync(name);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        await LoadAsync();
        return await inner.GetAllAsync();
    }

    public async Task<bool> RemoveAsync(string name)
    {
        await LoadAsync();
        bool removed = await inner.RemoveAsync(name);

        if (removed)
        {
            await SaveAsync();
        }

        return removed;
    }

    private async Task LoadAsync()
    {
        if (loaded)
        {
            return;
        }

        if (File.Exists(path))
        {
            string json = await File.ReadAllTextAsync(path);

            if (!string.IsNullOrWhiteSpace(json))
            {
                foreach (ProductRecord record in JsonSerializer.Deserialize<List<ProductRecord>>(json)!)
                {
                    await inner.AddAsync(record.ExpirationDate is DateOnly expiration
                        ? new PerishableProduct(record.Name, record.Price, record.Stock, expiration)
                        : new Product(record.Name, record.Price, record.Stock));
                }
            }
        }

        loaded = true;
    }

    private async Task SaveAsync()
    {
        IEnumerable<ProductRecord> records = (await inner.GetAllAsync()).Select(p =>
            new ProductRecord(p.Name, p.Price, p.Stock, (p as PerishableProduct)?.ExpirationDate));

        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(records));
    }
}
