using MediatR;

namespace Sales.Application.Commands.CancelSale
{
    public record CancelSaleCommand(Guid Id) : IRequest;
}
