using MediatR;
using Sales.Application.Events;
using Sales.Application.Interfaces;
using Sales.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Commands.CancelItem
{
    public class CancelItemCommandHandler : IRequestHandler<CancelItemCommand>
    {
        private readonly ISaleRepository _repository;
        private readonly IEventPublisher _publisher;

        public CancelItemCommandHandler(
            ISaleRepository repository,
            IEventPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task Handle(
            CancelItemCommand request,
            CancellationToken cancellationToken)
        {
            var sale = await _repository.GetByIdAsync(request.SaleId);

            if (sale is null)
                throw new DomainException("Sale not found.");

            sale.CancelItem(request.ItemId);

            await _repository.UpdateAsync(sale);

            await _publisher.PublishAsync(EventNames.ItemCancelled, sale);
        }
    }
}
