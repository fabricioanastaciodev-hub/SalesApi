using Sales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.Helpers
{
    public static class SaleBuilder
    {
        public static Sale CreateValidSale()
        {
            var sale = new Sale(
                "SALE-001",
                DateTime.UtcNow,
                "Customer Test",
                "Branch ANY");

            sale.AddItem(new SaleItem("Product A", 5, 100));

            return sale;
        }

        public static Sale CreateInvalidSaleQuantity()
        {
            var sale = new Sale(
                "SALE-002",
                DateTime.UtcNow,
                "Customer Test",
                "Branch ANY");

            sale.AddItem(new SaleItem("Product B", 0, 100));

            return sale;
        }

        public static Sale CreateInvalidSalePrice()
        {
            var sale = new Sale(
                "SALE-003",
                DateTime.UtcNow,
                "Customer Test",
                "Branch ANY");

            sale.AddItem(new SaleItem("Product C", 5, 0));

            return sale;
        }
    }
}
