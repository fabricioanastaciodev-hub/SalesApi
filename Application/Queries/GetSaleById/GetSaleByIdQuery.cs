using MediatR;
using Sales.Application.Responses;

namespace Sales.Application.Queries.GetSaleById
{
    public record GetSaleByIdQuery(Guid Id) : IRequest<SaleResponse?>;
}
