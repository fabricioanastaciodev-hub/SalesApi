using Sales.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Domain.Entities
{
    public class Sale
    {
        private readonly List<SaleItem> _items = [];
        private Sale()
        {
        }
        public Sale(
            string saleNumber,
            DateTime saleDate,
            string customer,
            string branch)
        {
            if (string.IsNullOrWhiteSpace(saleNumber))
                throw new DomainException("Sale number is required.");

            if (string.IsNullOrWhiteSpace(customer))
                throw new DomainException("Customer is required.");

            if (string.IsNullOrWhiteSpace(branch))
                throw new DomainException("Branch is required.");

            Id = Guid.NewGuid();

            SaleNumber = saleNumber;
            SaleDate = saleDate;
            Customer = customer;
            Branch = branch;
        }

        public Guid Id { get; private set; }
        public string SaleNumber { get; private set; }
        public DateTime SaleDate { get; private set; }
        public string Customer { get; private set; }
        public string Branch { get; private set; }
        public bool IsCancelled { get; private set; }
        public IReadOnlyCollection<SaleItem> Items =>
            _items.AsReadOnly();
        public decimal TotalAmount =>
            _items
                .Where(x => !x.IsCancelled)
                .Sum(x => x.TotalAmount);
        
        public void AddItem(SaleItem item)
        {
            _items.Add(item);
        }
        
        public void Cancel()
        {
            if (IsCancelled)
                throw new DomainException("Sale is already cancelled.");

            IsCancelled = true;

            //Cancela também os itens.
            foreach (var item in _items)
            {
                item.Cancel();
            }
        }

        public void CancelItem(Guid itemId)
        {
            var item = _items.FirstOrDefault(x => x.Id == itemId);

            if (item is null)
                throw new DomainException("Item not found.");

            item.Cancel();
        }

        public void Update(
            string customer,
            string branch,
            DateTime saleDate)
        {
            Customer = customer;
            Branch = branch;
            SaleDate = saleDate;
        }
        //public void ClearItems()
        //{
        //    _items.Clear();
        //}

        public void ReplaceItems(IEnumerable<SaleItem> items)
        {
            _items.Clear();
            _items.AddRange(items);
        }

        public void AddOrUpdateItem(string product, int quantity, decimal unitPrice)
        {
            if (IsCancelled)
                throw new DomainException("Cannot add items to a cancelled sale.");

            if (string.IsNullOrWhiteSpace(product))
                throw new DomainException("Product is required.");

            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            var existingItem = _items.FirstOrDefault(x =>
                x.Product.Equals(product, StringComparison.OrdinalIgnoreCase)
                && !x.IsCancelled);

            if (existingItem is not null)
            {
                existingItem.IncreaseQuantity(quantity);
                return;
            }

            _items.Add(new SaleItem(product, quantity, unitPrice));
        }
    }
}
