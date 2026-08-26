using Bogus;
using Sales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.Helpers
{
    public static class SaleFaker
    {
        private static readonly Faker faker = new();

        /// <summary>
        /// Se passar mais de 1 item será utilizado quantidade de 1 a 10 se não será fixado em 10.
        /// Até porque a regra em dominio não deixa passar de 20 em calculo de desconto.
        /// Se quiser testar com mais de 20, pode ser que falhe o teste, com erro de desconto em alguns cenários.
        /// </summary>
        /// <param name="itemsCount"></param>
        /// <returns></returns>
        public static Sale CreateSale(int itemsCount = 1)
        {
            var sale = new Sale(
                faker.Random.AlphaNumeric(8).ToUpper(),
                DateTime.UtcNow,
                faker.Person.FullName,
                faker.Company.CompanyName());

            if (itemsCount > 1)
            {
                var items = CreateItems(itemsCount);

                foreach (var item in items)
                {
                    sale.AddItem(item);
                }
            } else
            {
                sale.AddItem(CreateItem(10));
            }

            return sale;
        }

        public static List<SaleItem> CreateItems(int count)
        {
            return Enumerable.Range(0, count)
                .Select(_ => new SaleItem(
                    faker.Commerce.ProductName(),
                    faker.Random.Int(1, 10), 
                    faker.Random.Decimal(10, 500)))
                .ToList();
        }

        public static SaleItem CreateItem(int quantity = 1)
        {
            return new SaleItem(
                faker.Commerce.ProductName(),
                quantity,
                faker.Random.Decimal(10, 500));
        }
    }
}
