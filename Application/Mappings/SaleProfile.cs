using AutoMapper;
using Sales.Application.Responses;
using Sales.Domain.Entities;

namespace Sales.Application.Mappings
{
    public class SaleProfile : Profile
    {
        public SaleProfile()
        {
            CreateMap<Sale, SaleResponse>();
            CreateMap<SaleItem, SaleItemResponse>();
        }
    }
}
