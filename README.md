# Warehouse

A C# warehouse management project designed to practice automated testing, with a focus on unit testing, mocking dependencies, and verifying component interactions.

## Functionality

- Manage products and their stock quantities in memory.
- Check product availability and current stock.
- Add and remove stock.
- Create orders and check whether they can be fulfilled.
- Fulfill orders and update stock quantities.
- Handle invalid input, insufficient stock, unknown products, and duplicate fulfillment.

## Testing

- `WarehouseTests`: Test stock management and input validation.
- `OrderTests`: Test order fulfillment using the actual warehouse implementation.
- `OrderMockTests`: Test orders in isolation by mocking the `IWarehouse` interface and verifying method calls with Moq.

## Technologies

- C# / .NET 8
- xUnit
- Moq
- Coverlet

## Running the tests

From the repository root:

    dotnet test Warehouse.slnx