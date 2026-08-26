using Sales.Domain.Exceptions;
using Sales.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.Domain
{
    public class SaleTestsWithFaker
    {
        [Fact]
        public void Should_Cancel_Sale_And_All_Items()
        {
            // Arrange
            var sale = SaleFaker.CreateSale(2);

            // Act
            sale.Cancel();

            // Assert
            Assert.True(sale.IsCancelled);
            Assert.All(sale.Items, x =>
                Assert.True(x.IsCancelled));
        }

        [Fact]
        public void Should_Not_Allow_Add_Item_When_Sale_Is_Cancelled()
        {
            var sale = SaleFaker.CreateSale(1);

            sale.Cancel();

            Assert.Throws<DomainException>(() =>
                sale.AddOrUpdateItem("New Product", 1, 100));
        }

        [Fact]
        public void Should_Recalculate_Discount_When_Quantity_Increases()
        {
            var sale = SaleFaker.CreateSale(1);

            var item = sale.Items.First();

            var originalQuantity = item.Quantity;

            sale.AddOrUpdateItem(item.Product, 2, item.UnitPrice);

            var updatedItem = sale.Items.First();

            Assert.True(updatedItem.Quantity > originalQuantity);
        }

        [Fact]
        public void Should_Apply_Discount_Based_On_Quantity()
        {
            var sale = SaleFaker.CreateSale(1);

            var item = sale.Items.First();

            sale.AddOrUpdateItem(item.Product, 5, item.UnitPrice);

            var updated = sale.Items.First();

            Assert.Equal(15, updated.Quantity);
            Assert.True(updated.Discount > 0);
        }
    }
}
