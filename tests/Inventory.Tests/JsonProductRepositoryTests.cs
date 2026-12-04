using Inventory.Core;

namespace Inventory.Tests;

public class JsonProductRepositoryTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

    public void Dispose()
    {
        File.Delete(path);
        File.Delete(path + ".tmp");
    }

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
    public async Task FreshInstance_SeesStockAfterSellAndUpdate()
    {
        var first = new JsonProductRepository(path);
        var rice = new Product("Rice", 1200m, 7);
        await first.AddAsync(rice);
        rice.Sell(3, new DateOnly(2030, 1, 1));
        await first.UpdateAsync(rice);

        var loaded = await new JsonProductRepository(path).FindByNameAsync("Rice");

        Assert.Equal(4, loaded!.Stock);
    }

    [Fact]
    public async Task FreshInstance_SeesStockAfterRestockAndUpdate()
    {
        var first = new JsonProductRepository(path);
        var rice = new Product("Rice", 1200m, 7);
        await first.AddAsync(rice);
        rice.Restock(5);
        await first.UpdateAsync(rice);

        var loaded = await new JsonProductRepository(path).FindByNameAsync("Rice");

        Assert.Equal(12, loaded!.Stock);
    }

    [Fact]
    public async Task Update_ProductNotStoredInRepository_Throws()
    {
        var repository = new JsonProductRepository(path);
        await repository.AddAsync(new Product("Rice", 1200m, 7));

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(new Product("Rice", 1200m, 7)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(new Product("Beans", 900m, 1)));
    }

    [Fact]
    public async Task Save_LeavesNoTempFileBehind()
    {
        await new JsonProductRepository(path).AddAsync(new Product("Rice", 1200m, 7));

        Assert.True(File.Exists(path));
        Assert.False(File.Exists(path + ".tmp"));
    }

    [Fact]
    public async Task Add_WhenSaveFails_ThrowsAndLeavesRepositoryUnchanged()
    {
        var repository = new JsonProductRepository(UnwritablePath);

        await Assert.ThrowsAsync<DirectoryNotFoundException>(() => repository.AddAsync(new Product("Rice", 1200m, 7)));

        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Remove_WhenSaveFails_ThrowsAndKeepsProduct()
    {
        string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);
        string filePath = Path.Combine(folder, "products.json");
        var repository = new JsonProductRepository(filePath);
        await repository.AddAsync(new Product("Rice", 1200m, 7));
        Directory.Delete(folder, true);

        await Assert.ThrowsAsync<DirectoryNotFoundException>(() => repository.RemoveAsync("Rice"));

        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Load_InvalidJson_ThrowsInvalidDataExceptionNamingTheFile()
    {
        await File.WriteAllTextAsync(path, "not json");

        var error = await Assert.ThrowsAsync<InvalidDataException>(() => new JsonProductRepository(path).GetAllAsync());

        Assert.Contains(path, error.Message);
    }

    [Fact]
    public async Task Load_NullJson_ThrowsInvalidDataException()
    {
        await File.WriteAllTextAsync(path, "null");

        await Assert.ThrowsAsync<InvalidDataException>(() => new JsonProductRepository(path).GetAllAsync());
    }

    [Fact]
    public async Task Load_InvalidRecord_ThrowsInvalidDataExceptionAndFailsTheSameWayTwice()
    {
        await File.WriteAllTextAsync(path,
            """[{"Name":"Rice","Price":1200,"Stock":7},{"Name":"Beans","Price":0,"Stock":1}]""");
        var repository = new JsonProductRepository(path);

        var first = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());
        var second = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());

        Assert.Contains(path, first.Message);
        Assert.IsType<ArgumentException>(first.InnerException, exactMatch: false);
        Assert.Contains(path, second.Message);
    }

    [Fact]
    public async Task Load_NullElement_ThrowsInvalidDataExceptionNamingTheFile()
    {
        await File.WriteAllTextAsync(path, "[null]");
        var repository = new JsonProductRepository(path);

        var first = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());
        var second = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());

        Assert.Contains(path, first.Message);
        Assert.Contains(path, second.Message);
    }

    [Fact]
    public async Task Load_DuplicateNames_ThrowsInvalidDataExceptionNamingTheFile()
    {
        await File.WriteAllTextAsync(path,
            """[{"Name":"Rice","Price":1,"Stock":1},{"Name":"RICE","Price":2,"Stock":2}]""");
        var repository = new JsonProductRepository(path);

        var first = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());
        var second = await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());

        Assert.Contains(path, first.Message);
        Assert.Contains(path, second.Message);
    }

    private static string UnwritablePath => Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "products.json");

    [Fact]
    public async Task Add_DuplicateName_ThrowsAndLeavesFileUnchanged()
    {
        var repository = new JsonProductRepository(path);
        await repository.AddAsync(new Product("Rice", 1200m, 7));

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.AddAsync(new Product("RICE", 1m, 1)));

        Assert.Single(await new JsonProductRepository(path).GetAllAsync());
    }
}
