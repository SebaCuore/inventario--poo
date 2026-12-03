using Inventory.Core;

namespace Inventory.Tests;

public class InMemoryProductRepositoryTests
{
    private readonly IProductRepository repository = new InMemoryProductRepository();

    [Fact]
    public void GetAll_EmptyRepository_ReturnsEmptyList()
    {
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void Add_NewProduct_StoresIt()
    {
        var milk = new Product("Milk", 1500m, 10);

        repository.Add(milk);

        Assert.Same(milk, Assert.Single(repository.GetAll()));
    }

    [Fact]
    public void Add_DuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        repository.Add(new Product("Milk", 1500m, 10));

        Assert.Throws<InvalidOperationException>(() => repository.Add(new Product("milk", 900m, 5)));
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void Add_Null_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => repository.Add(null!));
    }

    [Fact]
    public void FindByName_ExistingIgnoringCase_ReturnsIt()
    {
        var milk = new Product("Milk", 1500m, 10);
        repository.Add(milk);

        Assert.Same(milk, repository.FindByName("MILK"));
    }

    [Fact]
    public void FindByName_NonExistent_ReturnsNull()
    {
        Assert.Null(repository.FindByName("Milk"));
    }

        [Fact]
    public void Remove_Existing_ReturnsTrueAndRemovesIt()
    {
        repository.Add(new Product("Milk", 1500m, 10));

        bool removed = repository.Remove("Milk");

        Assert.True(removed);
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void Remove_NonExistent_ReturnsFalse()
    {
        repository.Add(new Product("Bread", 800m, 20));

        bool removed = repository.Remove("Milk");

        Assert.False(removed);
        Assert.NotNull(repository.FindByName("Bread"));
    }
}