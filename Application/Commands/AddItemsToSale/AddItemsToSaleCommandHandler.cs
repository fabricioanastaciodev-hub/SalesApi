using MediatR;
using Sales.Application.Interfaces;
using Sales.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.AddItemsToSale
{
    public class AddItemsToSaleCommandHandler : IRequestHandler<AddItemsToSaleCommand>
    {
        private readonly ISaleRepository _repository;
        private readonly IEventPublisher _publisher;

        public AddItemsToSaleCommandHandler(
            ISaleRepository repository,
            IEventPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task Handle(AddItemsToSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = await _repository.GetByIdAsync(request.SaleId);

            if (sale is null)
                throw new DomainException("Sale not found.");

            foreach (var item in request.Items)
            {
                sale.AddOrUpdateItem(item.Product, item.Quantity, item.UnitPrice);
            }

            await _repository.UpdateAsync(sale);

            await _publisher.PublishAsync("SaleModified", sale);
        }
    }
}
