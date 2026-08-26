using MediatR;
using Sales.Application.Responses;
using Sales.Domain.Entities;

namespace Sales.Application.Queries.GetAllSales
{
    public record GetAllSalesQuery() : IRequest<IEnumerable<SaleResponse>>;
}
