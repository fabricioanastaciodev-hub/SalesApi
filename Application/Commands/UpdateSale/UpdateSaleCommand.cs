using MediatR;
using Sales.Application.Commands.CreateSaleItem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.UpdateSale
{
    public class UpdateSaleCommand : IRequest
    {
        public Guid Id { get; set; }

        public DateTime SaleDate { get; set; }

        public string Customer { get; set; } = string.Empty;

        public string Branch { get; set; } = string.Empty;

        public List<CreateSaleItemCommand> Items { get; set; } = []; 
    }
}
