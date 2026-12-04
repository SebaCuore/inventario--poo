namespace Inventory.Core;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task<Product?> FindByNameAsync(string name);
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<bool> RemoveAsync(string name);
    // Persists changes made to a product already in the repository (e.g. after Sell or Restock).
    Task UpdateAsync(Product product);
}
