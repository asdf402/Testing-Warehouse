using Warehouse.Exceptions;
using Moq;

namespace Warehouse.Tests
{
    public class OrderMockTests
    {
        private Mock<IWarehouse> mockWarehouse;
        private Order order;

        public OrderMockTests()
        {
            this.mockWarehouse = new Mock<IWarehouse>();

            this.mockWarehouse
                .Setup(w => w.HasProduct("Tee"))
                .Returns(true);

            this.mockWarehouse
                .Setup(w => w.CurrentStock("Tee"))
                .Returns(100);

            this.order = new Order("Tee", 10);
        }

        [Fact]
        public void CanFulfillOrder_With_Enough_Stock_Returns_True()
        {
            var result = this.order.CanFulfillOrder(this.mockWarehouse.Object);

            Assert.True(result);
            this.mockWarehouse.Verify(w => w.HasProduct("Tee"), Times.Once);
            this.mockWarehouse.Verify(w => w.CurrentStock("Tee"), Times.Once);
        }

        [Fact]
        public void CanFulfillOrder_With_Not_Enough_Stock_Returns_False()
        {
            var order = new Order("Tee", 100_000);

            var result = order.CanFulfillOrder(this.mockWarehouse.Object);

            Assert.False(result);
            this.mockWarehouse.Verify(w => w.HasProduct("Tee"), Times.Once);
            this.mockWarehouse.Verify(w => w.CurrentStock("Tee"), Times.Once);
        }

        [Fact]
        public void CanFulfillOrder_With_Unknown_Product_Returns_False()
        {
            var order = new Order("Dog", 2);

            this.mockWarehouse
                .Setup(w => w.HasProduct("Dog"))
                .Returns(false);

            var result = order.CanFulfillOrder(this.mockWarehouse.Object);

            Assert.False(result);
            this.mockWarehouse.Verify(w => w.HasProduct("Dog"), Times.Once);
            this.mockWarehouse.Verify(w => w.CurrentStock("Dog"), Times.Never);
        }

        [Fact]
        public void Fulfill_With_Enough_Stock_Marks_Order_As_Fulfilled()
        {
            this.mockWarehouse
                .Setup(w => w.TakeStock("Tee", 10));

            this.order.Fulfill(this.mockWarehouse.Object);

            Assert.True(this.order.IsFulfilled());
            this.mockWarehouse.Verify(w => w.TakeStock("Tee", 10), Times.Once);
        }

        [Fact]
        public void Fulfill_With_Enough_Stock_Removes_Stock_From_Warehouse()
        {
            this.order.Fulfill(this.mockWarehouse.Object);

            this.mockWarehouse.Verify(w => w.TakeStock("Tee", 10), Times.Once);
        }

        [Fact]
        public void Fulfill_When_Called_Twice_Throws_OrderAlreadyFulfilledException()
        {
            this.order.Fulfill(this.mockWarehouse.Object);

            Assert.Throws<OrderAlreadyFulfilledException>(() => this.order.Fulfill(this.mockWarehouse.Object));
            this.mockWarehouse.Verify(w => w.TakeStock("Tee", 10), Times.Once);
        }

        [Fact]
        public void Fulfill_With_Unknown_Product_Rethrows_NoSuchProductException()
        {
            var order = new Order("not tee", 10);

            this.mockWarehouse
                .Setup(w => w.TakeStock("not tee", 10))
                .Throws(new NoSuchProductException("not tee"));

            Assert.Throws<NoSuchProductException>(() => order.Fulfill(this.mockWarehouse.Object));
            Assert.False(order.IsFulfilled());
            this.mockWarehouse.Verify(w => w.TakeStock("not tee", 10), Times.Once);
        }

        [Fact]
        public void Fulfill_With_Insufficient_Stock_Rethrows_InsufficientStockException()
        {
            var order = new Order("Tee", 1_000);

            this.mockWarehouse
                .Setup(w => w.TakeStock("Tee", 1_000))
                .Throws(new InsufficientStockException("Tee", 100, 1_000));

            Assert.Throws<InsufficientStockException>(() => order.Fulfill(this.mockWarehouse.Object));
            Assert.False(order.IsFulfilled());
            this.mockWarehouse.Verify(w => w.TakeStock("Tee", 1_000), Times.Once);
        }

        [Fact]
        public void Fulfill_When_Warehouse_Throws_Order_Remains_Unfulfilled()
        {
            var order = new Order("Tee", 1_000);

            this.mockWarehouse
                .Setup(w => w.TakeStock("Tee", 1_000))
                .Throws(new InsufficientStockException("Tee", 100, 1_000));

            Assert.Throws<InsufficientStockException>(() => order.Fulfill(this.mockWarehouse.Object));
            Assert.False(order.IsFulfilled());
        }
    }
}
