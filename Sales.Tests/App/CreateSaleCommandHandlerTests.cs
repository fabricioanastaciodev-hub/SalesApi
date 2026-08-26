using Sales.Application.Commands.CreateSale;
using Sales.Application.Commands.CreateSaleItem;
using Sales.Application.Interfaces;
using Sales.Domain.Entities;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.App
{
    public class CreateSaleCommandHandlerTests
    {
        [Fact]
        public async Task Should_Create_Sale_And_Publish_Event()
        {
            var repo = Substitute.For<ISaleRepository>();
            var publisher = Substitute.For<IEventPublisher>();

            var handler = new CreateSaleCommandHandler(repo, publisher);

            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                Customer = "Customer",
                Branch = "Branch",
                Items =
                [
                    new CreateSaleItemCommand
                {
                    Product = "Product",
                    Quantity = 5,
                    UnitPrice = 100
                }
                ]
            };

            var result = await handler.Handle(command, CancellationToken.None);

            await repo.Received(1).AddAsync(Arg.Any<Sale>());
            await publisher.Received(1).PublishAsync("SaleCreated", Arg.Any<object>());

            Assert.NotEqual(Guid.Empty, result);
        }
    }
}
