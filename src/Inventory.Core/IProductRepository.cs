namespace Inventory.Core;

public interface IProductRepository
{
    void Add(Product product);
    Product? FindByName(string name);
    IReadOnlyList<Product> GetAll();
    bool Remove(string name);
}
