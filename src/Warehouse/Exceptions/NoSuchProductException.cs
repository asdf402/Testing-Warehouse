namespace Warehouse.Exceptions
{
    public class NoSuchProductException : Exception
    {
        public NoSuchProductException(string product)
            : base($"no product, named {product} found")
        {
        }
    }
}
