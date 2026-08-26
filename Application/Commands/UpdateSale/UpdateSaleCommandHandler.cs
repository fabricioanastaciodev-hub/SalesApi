using MediatR;
using Sales.Application.Events;
using Sales.Application.Interfaces;
using Sales.Domain.Entities;
using Sales.Domain.Exceptions;

namespace Sales.Application.Commands.UpdateSale
{
    public class UpdateSaleCommandHandler : IRequestHandler<UpdateSaleCommand>
    {
        private readonly ISaleRepository _repository;
        private readonly IEventPublisher _publisher;

        public UpdateSaleCommandHandler(
            ISaleRepository repository,
            IEventPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task Handle(
            UpdateSaleCommand request,
            CancellationToken cancellationToken)
        {
            var sale = await _repository.GetByIdAsync(request.Id);

            if (sale is null)
                throw new DomainException("Sale not found.");

            sale.Update(
                request.Customer,
                request.Branch,
                request.SaleDate);

            //sale.ClearItems();

            //foreach (var item in request.Items)
            //{
            //    sale.AddItem(new SaleItem(
            //        item.Product,
            //        item.Quantity,
            //        item.UnitPrice));
            //}

            var items = request.Items.Select(x =>
            new SaleItem(
                x.Product,
                x.Quantity,
                x.UnitPrice));

            sale.ReplaceItems(items);

            await _repository.UpdateAsync(sale);

            //await _publisher.PublishAsync("SaleModified", sale);
            await _publisher.PublishAsync(EventNames.SaleModified, sale);
        }
    }
}
