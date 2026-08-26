using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.CreateSaleItem
{
    public class CreateSaleItemCommand
    {
        public string Product { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
