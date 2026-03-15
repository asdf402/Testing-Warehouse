namespace Warehouse
{
    internal class Order : IOrder
    {
        public Order(string product, int amount)
        {
            throw new NotImplementedException();
        }

        public bool CanFulfillOrder(IWarehouse warehouse)
        {
            throw new NotImplementedException();
        }

        public void Fulfill(IWarehouse warehouse)
        {
            throw new NotImplementedException();
        }

        public bool IsFulfilled()
        {
            throw new NotImplementedException();
        }
    }
}
