using MediatR;
using Sales.Application.Interfaces;
using Sales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.CreateSale
{
    public class CreateSaleCommandHandler
    : IRequestHandler<CreateSaleCommand, Guid>
    {
        private readonly ISaleRepository _repository;
        private readonly IEventPublisher _publisher;

        public CreateSaleCommandHandler(
            ISaleRepository repository,
            IEventPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task<Guid> Handle(
            CreateSaleCommand request,
            CancellationToken cancellationToken)
        {
            var sale = new Sale(
                request.SaleNumber,
                request.SaleDate,
                request.Customer,
                request.Branch);

            foreach (var item in request.Items)
            {
                sale.AddItem(new SaleItem(
                    item.Product,
                    item.Quantity,
                    item.UnitPrice));
            }

            await _repository.AddAsync(sale);

            await _publisher.PublishAsync("SaleCreated", sale);

            return sale.Id;
        }
    }
}
