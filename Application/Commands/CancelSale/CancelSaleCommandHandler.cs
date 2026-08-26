using MediatR;
using Sales.Application.Events;
using Sales.Application.Interfaces;
using Sales.Domain.Exceptions;

namespace Sales.Application.Commands.CancelSale
{
    public class CancelSaleCommandHandler : IRequestHandler<CancelSaleCommand>
    {
        private readonly ISaleRepository _repository;
        private readonly IEventPublisher _publisher;

        public CancelSaleCommandHandler(
            ISaleRepository repository,
            IEventPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task Handle(
            CancelSaleCommand request,
            CancellationToken cancellationToken)
        {
            var sale = await _repository.GetByIdAsync(request.Id);

            if (sale is null)
                throw new DomainException("Sale not found.");

            sale.Cancel();

            await _repository.UpdateAsync(sale);

            await _publisher.PublishAsync(EventNames.SaleCancelled, sale);
        }
    }
}
