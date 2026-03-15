namespace Warehouse
{
    public interface IOrder
    {
        bool IsFulfilled();

        bool CanFulfillOrder(IWarehouse warehouse);

        void Fulfill(IWarehouse warehouse);
    }
}
