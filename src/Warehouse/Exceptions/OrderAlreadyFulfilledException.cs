namespace Warehouse.Exceptions
{
    public class OrderAlreadyFulfilledException : Exception
    {
        public OrderAlreadyFulfilledException()
            : base("the order is allready fulfilled")
        {
        }
    }
}
