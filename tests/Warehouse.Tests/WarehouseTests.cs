using Warehouse.Exceptions;

namespace Warehouse.Tests
{
    public class WarehouseTests
    {
        private WarehouseService warehouse;

        public WarehouseTests()
        {
            this.warehouse = new WarehouseService();
        }

        [Fact]
        public void AddStock_With_New_Product_Adds_Product_And_Amount()
        {
            this.warehouse.AddStock("RTX 5090", 10);

            Assert.True(this.warehouse.HasProduct("RTX 5090"));
            Assert.Equal(10, this.warehouse.CurrentStock("RTX 5090"));
        }

        [Fact]
        public void AddStock_With_Negative_Amount_Throws_ArgumentOutOfRangeException()
        {
            Assert.ThrowsAny<ArgumentOutOfRangeException>(() => this.warehouse.AddStock("IPhone 17 Pro Max Ultra Wide Curved With 9 Cameras", 7));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void AddStock_With_Invalid_Product_Throws_ArgumentException(string? product)
        {
            Assert.ThrowsAny<ArgumentException>(() => this.warehouse.AddStock(product, 5));
        }

        [Fact]
        public void CurrentStock_With_ExistingProduct_Returns_Correct_Amount()
        {
            this.warehouse.AddStock("Banana", 7);

            var result = this.warehouse.CurrentStock("Banana");

            Assert.Equal(7, result);
        }

        [Fact]
        public void CurrentStock_After_Adding_Stock_Twice_Returns_Sum()
        {
            this.warehouse.AddStock("Dog", 2);
            this.warehouse.AddStock("Dog", 3);

            var result = this.warehouse.CurrentStock("Dog");

            Assert.Equal(5, result);
        }

        [Fact]
        public void CurrentStock_With_Unknown_Product_Throws_NoSuchProductException()
        {
            Assert.Throws<NoSuchProductException>(() => this.warehouse.CurrentStock("Cat"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void CurrentStock_With_Invalid_Product_Throws_ArgumentException(string? product)
        {
            Assert.ThrowsAny<ArgumentException>(() => this.warehouse.CurrentStock(product));
        }

        [Fact]
        public void HasProduct_With_Existing_Product_Returns_True()
        {
            this.warehouse.AddStock("Bread", 42);

            var result = this.warehouse.HasProduct("Bread");

            Assert.True(result);
        }

        [Fact]
        public void HasProduct_With_Unknown_Product_Returns_False()
        {
            var result = this.warehouse.HasProduct("RottenMilk");

            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void HasProduct_With_Invalid_Product_Throws_ArgumentException(string? product)
        {
            Assert.ThrowsAny<ArgumentException>(() => this.warehouse.HasProduct(product));
        }

        [Fact]
        public void TakeStock_With_Valid_Amount_Decreases_Stock()
        {
            this.warehouse.AddStock("Pen", 69);

            this.warehouse.TakeStock("Pen", 9);

            var result = this.warehouse.CurrentStock("Pen");
            Assert.Equal(60, result);
        }

        [Fact]
        public void TakeStock_With_Zero_Amount_Does_Not_Change_Stock()
        {
            this.warehouse.AddStock("Pen", 69);

            this.warehouse.TakeStock("Pen", 0);

            var result = this.warehouse.CurrentStock("Pen");
            Assert.Equal(69, result);
        }

        [Fact]
        public void TakeStock_With_Unknown_Product_Throws_NoSuchProductException()
        {
            this.warehouse.AddStock("Coffee", 1_000);

            Assert.Throws<InsufficientStockException>(() => this.warehouse.TakeStock("Cofe", 100));
        }

        [Fact]
        public void TakeStock_With_Too_Large_Amount_Throws_InsufficientStockException()
        {
            this.warehouse.AddStock("Coffee", 1_000);

            Assert.Throws<InsufficientStockException>(() => this.warehouse.TakeStock("Coffee", 100_000));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void TakeStock_With_Invalid_Product_Throws_ArgumentException(string? product)
        {
            Assert.ThrowsAny<ArgumentException>(() => this.warehouse.TakeStock(product, 3));
        }
    }
}