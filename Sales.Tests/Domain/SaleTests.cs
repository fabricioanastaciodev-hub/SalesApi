using Sales.Domain.Entities;
using Sales.Domain.Exceptions;
using Sales.Domain.Services;
using Sales.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.Domain
{
    public class SaleTests
    {
        [Fact]
        public void Should_Calculate_Total_Correctly()
        {
            var sale = SaleBuilder.CreateValidSale();

            var total = sale.TotalAmount;

            Assert.True(total > 0);
        }

        [Fact]
        public void Should_Cancel_Sale()
        {
            var sale = SaleBuilder.CreateValidSale();

            sale.Cancel();

            Assert.True(sale.IsCancelled);
        }

        [Fact]
        public void Should_Cancel_Item()
        {
            var sale = SaleBuilder.CreateValidSale();

            var itemId = sale.Items.First().Id;

            sale.CancelItem(itemId);

            Assert.True(sale.Items.First().IsCancelled);
        }

        [Fact]
        public void Should_Throw_When_Cancelling_Invalid_Item()
        {
            var sale = SaleBuilder.CreateValidSale();

            Assert.Throws<DomainException>(() =>
                sale.CancelItem(Guid.NewGuid()));
        }

        [Fact]
        public void Should_Cancel_Sale_Even_If_Item_Is_Already_Cancelled()
        {
            // Arrange
            var sale = new Sale(
                "SALE-001",
                DateTime.UtcNow,
                "Customer",
                "Branch");

            sale.AddItem(new SaleItem("Product A", 2, 100));

            var itemId = sale.Items.First().Id;

            // Act
            sale.CancelItem(itemId); // item já cancelado manualmente
            sale.Cancel(); // cancela venda

            // Assert
            Assert.True(sale.IsCancelled);
            Assert.True(sale.Items.First().IsCancelled);
        }

        [Fact]
        public void Should_Not_Allow_Add_Item_When_Sale_Is_Cancelled()
        {
            // Arrange
            var sale = new Sale(
                "SALE-002",
                DateTime.UtcNow,
                "Customer",
                "Branch");

            sale.Cancel();

            // Act & Assert
            Assert.Throws<DomainException>(() =>
                sale.AddOrUpdateItem("Product A", 1, 100));
        }

        [Fact]
        public void Should_Cancel_Sale_And_All_Items()
        {
            // Arrange
            var sale = new Sale(
                "SALE-003",
                DateTime.UtcNow,
                "Customer",
                "Branch");

            var item1 = new SaleItem("Product A", 2, 100);
            var item2 = new SaleItem("Product B", 3, 200);

            sale.AddItem(item1);
            sale.AddItem(item2);

            // Act
            sale.Cancel();

            // Assert
            Assert.True(sale.IsCancelled);

            Assert.All(sale.Items, item =>
            {
                Assert.True(item.IsCancelled);
            });
        }

        [Fact]
        public void Should_Have_Sale_With_3_Items()
        {
            // Arrange
            var sale = new Sale(
                "SALE-003",
                DateTime.UtcNow,
                "Customer",
                "Branch");

            var item1 = new SaleItem("Product A", 2, 100);
            var item2 = new SaleItem("Product B", 3, 200);
            var item3 = new SaleItem("Product C", 4, 200);

            sale.AddItem(item1);
            sale.AddItem(item2);
            sale.AddItem(item3);

            Assert.Equal(3, sale.Items.Count());
        }

        [Fact]
        public void Should_Recalculate_Discount_When_Item_Is_Increased_And_Reverted()
        {
            var sale = new Sale(
                "SALE-100",
                DateTime.UtcNow,
                "Customer",
                "Branch");

            // 1 item com 3 unidades (SEM desconto)
            sale.AddItem(new SaleItem("Product A", 3, 100));

            var item = sale.Items.First();

            Assert.Equal(300, item.TotalAmount);
            Assert.Equal(0, item.Discount);

            // Act
            // adiciona mais 2 unidades -> total 5 (10% desconto)
            sale.AddOrUpdateItem("Product A", 2, 100);

            item = sale.Items.First();

            // 5 * 100 = 500
            // desconto 10% = 50
            Assert.Equal(5, item.Quantity);
            Assert.Equal(500, item.Quantity * item.UnitPrice);
            Assert.Equal(50, item.Discount);
            Assert.Equal(450, item.TotalAmount);

            // Act 2
            // cancela item inteiro
            item.Cancel();

            // cria outro fluxo simulando "reversão lógica"
            sale.AddItem(new SaleItem("Product A", 2, 100));

            var newItem = sale.Items.Last();

            // 2 unidades => sem desconto
            Assert.Equal(2, newItem.Quantity);
            Assert.Equal(0, newItem.Discount);
            Assert.Equal(200, newItem.TotalAmount);
        }


    }
}
