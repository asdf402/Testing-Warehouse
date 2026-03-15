using Warehouse.Exceptions;

namespace Warehouse
{
    public class Warehouse : IWarehouse
    {
        private Dictionary<string, int> stock;

        public Warehouse()
        {
            this.stock = new Dictionary<string, int>();
        }

        public void AddStock(string product, int amount)
        {
            this.CheckProductNameNotEmpty(product);
            this.CheckAmountNotNegative(amount);

            if (!this.HasProduct(product))
            {
                throw new NoSuchProductException(product);
            }

            this.stock[product] += amount;
        }

        public int CurrentStrock(string product)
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

            return this.stock.TryGetValue(product, out int result);
        }

        public void TakeStock(string product, int amount)
        {
            this.CheckProductNameNotEmpty(product);
            this.CheckAmountNotNegative(amount);

            int stockAmount = this.stock[product];

            if (!this.HasProduct(product))
            {
                throw new NoSuchProductException(product);
            }
            else if (amount > stockAmount)
            {
                throw new InsufficientStockException(product, stockAmount, amount);
            }

            this.stock[product] -= amount;
        }

        private void CheckProductNameNotEmpty(string product)
        {
            if (string.IsNullOrEmpty(product))
            {
                throw new ArgumentOutOfRangeException("product name should not be null or empty");
            }
        }

        private void CheckAmountNotNegative(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount should not be a negative number");
            }
        }
    }
}
