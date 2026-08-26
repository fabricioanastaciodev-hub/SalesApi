using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.AddItemsToSale
{
    public class AddItemsToSaleCommand : IRequest
    {
        public Guid SaleId { get; set; }
        public List<AddItemRequest> Items { get; set; } = [];
    }

    public class AddItemRequest
    {
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
