using Sales.Domain.Exceptions;
using Sales.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Domain.Entities
{
    public class SaleItem
    {
        public Guid Id { get; private set; }
        public string Product { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal Discount { get; private set; }
        public decimal TotalAmount { get; private set; }
        public bool IsCancelled { get; private set; }

        private SaleItem()
        {
        }

        public SaleItem(
            string product,
            int quantity,
            decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(product))
                throw new DomainException("Product is required.");

            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            if (unitPrice <= 0)
                throw new DomainException("Unit price must be greater than zero.");

            Id = Guid.NewGuid();

            Product = product;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Discount = DiscountCalculator.Calculate(
                quantity,
                unitPrice);
            TotalAmount =
                (quantity * unitPrice)
                - Discount;
        }

        public void Cancel()
        {
            //Deixei comentado pois não faz sentido o item já cancelado, dar exceção de já cancelado, exceto se
            //eu quisesse apresentar isso. 

           //if (IsCancelled)
           //     throw new DomainException("Item is already cancelled.");

            IsCancelled = true;
        }

        public void IncreaseQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            Quantity += quantity;

            Discount = DiscountCalculator.Calculate(Quantity, UnitPrice);

            TotalAmount = (Quantity * UnitPrice) - Discount;
        }
    }
}
