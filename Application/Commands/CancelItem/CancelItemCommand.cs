using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.CancelItem
{
    public record CancelItemCommand(Guid SaleId, Guid ItemId) : IRequest;
}
