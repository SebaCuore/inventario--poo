using Inventory.Core;

namespace Inventory.Tests;

public class JsonProductRepositoryTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

    public void Dispose() => File.Delete(path);

    [Fact]
    public async Task Load_MissingFile_YieldsEmptyRepository()
    {
        Assert.Empty(await new JsonProductRepository(path).GetAllAsync());
    }

    [Fact]
    public async Task Load_EmptyFile_YieldsEmptyRepository()
    {
        await File.WriteAllTextAsync(path, "");

        Assert.Empty(await new JsonProductRepository(path).GetAllAsync());
    }

    [Fact]
    public async Task FreshInstance_LoadsSavedRegularAndPerishableProducts()
    {
        var expiration = new DateOnly(2030, 5, 17);
        var first = new JsonProductRepository(path);
        await first.AddAsync(new Product("Rice", 1200.50m, 7));
        await first.AddAsync(new PerishableProduct("Milk", 1500m, 10, expiration));

        var loaded = await new JsonProductRepository(path).GetAllAsync();

        Assert.Equal(2, loaded.Count);
        var rice = Assert.IsType<Product>(loaded[0]);
        Assert.Equal(("Rice", 1200.50m, 7), (rice.Name, rice.Price, rice.Stock));
        var milk = Assert.IsType<PerishableProduct>(loaded[1]);
        Assert.Equal(("Milk", 1500m, 10, expiration), (milk.Name, milk.Price, milk.Stock, milk.ExpirationDate));
    }

    [Fact]
    public async Task FreshInstance_DoesNotSeeRemovedProduct()
    {
        var first = new JsonProductRepository(path);
        await first.AddAsync(new Product("Rice", 1200m, 7));
        await first.RemoveAsync("rice");

        Assert.Empty(await new JsonProductRepository(path).GetAllAsync());
    }

    [Fact]
    public async Task Add_DuplicateName_ThrowsAndLeavesFileUnchanged()
    {
        var repository = new JsonProductRepository(path);
        await repository.AddAsync(new Product("Rice", 1200m, 7));

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.AddAsync(new Product("RICE", 1m, 1)));

        Assert.Single(await new JsonProductRepository(path).GetAllAsync());
    }
}
