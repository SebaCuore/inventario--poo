using Inventory.Core;

namespace Inventory.Tests;

public class InMemoryProductRepositoryTests
{
    private readonly IProductRepository repository = new InMemoryProductRepository();

    [Fact]
    public async Task GetAll_EmptyRepository_ReturnsEmptyList()
    {
        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Add_NewProduct_StoresIt()
    {
        var milk = new Product("Milk", 1500m, 10);

        await repository.AddAsync(milk);

        Assert.Same(milk, Assert.Single(await repository.GetAllAsync()));
    }

    [Fact]
    public async Task Add_DuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        await repository.AddAsync(new Product("Milk", 1500m, 10));

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.AddAsync(new Product("milk", 900m, 5)));
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Add_Null_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null!));
    }

    [Fact]
    public async Task FindByName_ExistingIgnoringCase_ReturnsIt()
    {
        var milk = new Product("Milk", 1500m, 10);
        await repository.AddAsync(milk);

        Assert.Same(milk, await repository.FindByNameAsync("MILK"));
    }

    [Fact]
    public async Task FindByName_NonExistent_ReturnsNull()
    {
        Assert.Null(await repository.FindByNameAsync("Milk"));
    }

    [Fact]
    public async Task Remove_Existing_ReturnsTrueAndRemovesIt()
    {
        await repository.AddAsync(new Product("Milk", 1500m, 10));

        bool removed = await repository.RemoveAsync("Milk");

        Assert.True(removed);
        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Remove_NonExistent_ReturnsFalse()
    {
        await repository.AddAsync(new Product("Bread", 800m, 20));

        bool removed = await repository.RemoveAsync("Milk");

        Assert.False(removed);
        Assert.NotNull(await repository.FindByNameAsync("Bread"));
    }
}
