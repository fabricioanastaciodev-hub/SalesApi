using AutoMapper;
using MediatR;
using Sales.Application.Interfaces;
using Sales.Application.Responses;
using Sales.Domain.Entities;

namespace Sales.Application.Queries.GetAllSales
{
    public class GetAllSalesQueryHandler : IRequestHandler<GetAllSalesQuery, IEnumerable<SaleResponse>>
    {
        private readonly ISaleRepository _repository;
        private readonly IMapper _mapper;

        public GetAllSalesQueryHandler(ISaleRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SaleResponse>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
        {
            var sales = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SaleResponse>>(sales);
        }
    }
}
