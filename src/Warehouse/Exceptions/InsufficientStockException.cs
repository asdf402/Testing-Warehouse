namespace Warehouse.Exceptions
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string product, int amount, int requestedAmount)
            : base($"insufficient stock for \"{product}\"," +
                   $"with an available amount of {amount}," +
                   $"and a requested amount of {requestedAmount}")
        {
        }
    }
}
