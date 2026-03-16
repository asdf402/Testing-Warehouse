using Warehouse.Exceptions;

namespace Warehouse
{
    public class Order : IOrder
    {
        private bool isFulfilled;

        private string product;
        private int amount;

        public Order(string product, int amount)
        {
            this.CheckProductNameNotEmpty(product);
            this.CheckAmountNotSmallerThenTwo(amount);

            this.isFulfilled = false;
            this.product = product;
            this.amount = amount;
        }

        public bool CanFulfillOrder(IWarehouse warehouse)
        {
            this.CheckForNullReference(warehouse);

            return warehouse.HasProduct(this.product) &&
                   warehouse.CurrentStock(this.product) >= this.amount;
        }

        public void Fulfill(IWarehouse warehouse)
        {
            this.CheckForNullReference(warehouse);

            if (this.isFulfilled)
            {
                throw new OrderAlreadyFulfilledException();
            }

            warehouse.TakeStock(this.product, this.amount);
            this.isFulfilled = true;
        }

        public bool IsFulfilled()
        {
            return this.isFulfilled;
        }

        private void CheckProductNameNotEmpty(string product)
        {
            ArgumentException.ThrowIfNullOrEmpty(product);
        }

        private void CheckAmountNotSmallerThenTwo(int amount)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(amount, 1);
        }

        private void CheckForNullReference(IWarehouse warehouse)
        {
            ArgumentNullException.ThrowIfNull(warehouse);
        }
    }
}
