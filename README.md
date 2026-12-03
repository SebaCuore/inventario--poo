# Inventory with OOP and tests

C# console application to manage a shop's inventory: regular and perishable products, sales, restocking and expiration rules.

Practice project to consolidate object-oriented programming, C# fundamentals and unit testing with xUnit.

## Features
- Add regular or perishable products, with no duplicate names.
- Register sales and stock restocking.
- View all products with today's price and their status.
- Remove products.

## Business rules
- The name cannot be empty, the price must be greater than 0 and the stock cannot be negative.
- You cannot sell more than the available stock.
- An expired perishable product cannot be sold.
- A perishable product that expires in 3 days or less is sold with a 30% discount.

## Structure
| Project | Contents |
| --- | --- |
| `src/Inventory.Core` | Classes and rules: `Product`, `PerishableProduct`, `IProductRepository`, `InMemoryProductRepository` |
| `src/Inventory.ConsoleApp` | Console menu and validated input reading |
| `tests/Inventory.Tests` | Unit tests with xUnit |

## Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## How to use it
```bash
dotnet run --project src/Inventory.ConsoleApp
```

## How to run the tests
```bash
dotnet test
```

## Design decisions
- **Polymorphism for expiration rules:** `PerishableProduct` overrides `CanBeSold` and `SalePrice`, and the rest of the program does not distinguish types.
- **The date is passed as a parameter:** the rules do not read the clock, so tests are deterministic. The console is the only place that uses the real date.
- **Repository behind an interface:** the in-memory storage can be replaced by another (for example, a JSON file) without touching the console.

## v1 limitations
Data is kept in memory and is lost when the program exits.
