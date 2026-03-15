namespace Warehouse
{
    public interface IWarehouse
    {
        bool HasProduct(string product);

        int CurrentStrock(string product);

        void AddStock(string product, int amount);

        void TakeStock(string product, int amount);
    }
}
