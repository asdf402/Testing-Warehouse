using Warehouse.Exceptions;

namespace Warehouse.Tests
{
    public class OrderTests
    {
        private WarehouseService warehouse;
        private Order order;

        public OrderTests()
        {
            this.warehouse = new WarehouseService();
            this.warehouse.AddStock("Fidget Spinner", 100);
            this.order = new Order("Fidget Spinner", 10);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Order_Constructor_With_Invalid_Product_Throws_ArgumentException(string? product)
        {
            Assert.ThrowsAny<ArgumentException>(() => new Order(product, 5));
        }

        [Fact]
        public void Order_Constructor_With_Invalid_Amount_Throws_ArgumentException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Order("Key", 0));
        }

        [Fact]
        public void CanFulfillOrder_With_Enough_Stock_Returns_True()
        {
            var result = this.order.CanFulfillOrder(this.warehouse);

            Assert.True(result);
        }

        [Fact]
        public void CanFulfillOrder_With_Not_Enough_Stock_Returns_False()
        {
            var order = new Order("Fidget Spinner", 100_000);

            var result = order.CanFulfillOrder(this.warehouse);

            Assert.False(result);
        }

        [Fact]
        public void CanFulfillOrder_With_Unknown_Product_Returns_False()
        {
            var order = new Order("Dog", 2);

            var result = order.CanFulfillOrder(this.warehouse);

            Assert.False(result);
        }

        [Fact]
        public void CanFulfillOrder_With_Null_Warehouse_Throws_ArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => this.order.CanFulfillOrder(null));
        }

        [Fact]
        public void Fulfill_With_Enough_Stock_Marks_Order_As_Fulfilled()
        {
            this.order.Fulfill(this.warehouse);

            Assert.True(this.order.IsFulfilled());
        }

        [Fact]
        public void Fulfill_With_Enough_Stock_Removes_Stock_From_Warehouse()
        {
            this.order.Fulfill(this.warehouse);

            var result = this.warehouse.CurrentStock("Fidget Spinner");

            Assert.Equal(90, result);
        }

        [Fact]
        public void Fulfill_With_Null_Warehouse_Throws_ArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => this.order.Fulfill(null));
        }

        [Fact]
        public void Fulfill_When_Called_Twice_Throws_OrderAlreadyFulfilledException()
        {
            this.order.Fulfill(this.warehouse);

            Assert.Throws<OrderAlreadyFulfilledException>(() => this.order.Fulfill(this.warehouse));
        }

        [Fact]
        public void Fulfill_With_Unknown_Product_Rethrows_NoSuchProductException()
        {
            var order = new Order("Paper", 150);

            Assert.Throws<NoSuchProductException>(() => order.Fulfill(this.warehouse));
        }

        [Fact]
        public void Fulfill_With_Insufficient_Stock_Rethrows_InsufficientStockException()
        {
            var order = new Order("Fidget Spinner", 10_000);

            Assert.Throws<InsufficientStockException>(() => order.Fulfill(this.warehouse));
        }

        [Fact]
        public void Fulfill_When_Warehouse_Throws_Order_Remains_Unfulfilled()
        {
            var order = new Order("Fidget Spinner", 10_000);

            try
            {
                order.Fulfill(this.warehouse);
            }
            catch (InsufficientStockException)
            {
            }

            Assert.False(order.IsFulfilled());
        }

        [Fact]
        public void IsFulfilled_After_Creation_Returns_False()
        {
            var result = this.order.IsFulfilled();

            Assert.False(result);
        }
    }
}
