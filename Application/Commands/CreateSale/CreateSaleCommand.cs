using MediatR;
using Sales.Application.Commands.CreateSaleItem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.CreateSale
{
    public class CreateSaleCommand : IRequest<Guid>
    {
        public string SaleNumber { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; }

        public string Customer { get; set; } = string.Empty;

        public string Branch { get; set; } = string.Empty;

        public List<CreateSaleItemCommand> Items { get; set; } = [];
    }
}
