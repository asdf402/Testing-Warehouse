using Warehouse.Exceptions;

namespace Warehouse
{
    public class WarehouseService : IWarehouse
    {
        private Dictionary<string, int> stock;

        public WarehouseService()
        {
            this.stock = new Dictionary<string, int>();
        }

        public void AddStock(string product, int amount)
        {
            this.CheckProductNameNotEmpty(product);
            this.CheckAmountNotNegative(amount);

            if (this.HasProduct(product))
            {
                this.stock[product] += amount;
            }
            else
            {
                this.stock[product] = amount;
            }
        }

        public int CurrentStock(string product)
        {
            this.CheckProductNameNotEmpty(product);

            if (!this.HasProduct(product))
            {
                throw new NoSuchProductException(product);
            }

            return this.stock[product];
        }

        public bool HasProduct(string product)
        {
            this.CheckProductNameNotEmpty(product);

            return this.stock.ContainsKey(product);
        }

        public void TakeStock(string product, int amount)
        {
            this.CheckProductNameNotEmpty(product);
            this.CheckAmountNotNegative(amount);

            if (!this.HasProduct(product))
            {
                throw new NoSuchProductException(product);
            }

            int stockAmount = this.stock[product];

            if (amount > stockAmount)
            {
                throw new InsufficientStockException(product, stockAmount, amount);
            }

            this.stock[product] -= amount;
        }

        private void CheckProductNameNotEmpty(string product)
        {
            ArgumentException.ThrowIfNullOrEmpty(product);
        }

        private void CheckAmountNotNegative(int amount)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(amount);
        }
    }
}
