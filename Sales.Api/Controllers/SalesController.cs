using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.Commands.AddItemsToSale;
using Sales.Application.Commands.CancelItem;
using Sales.Application.Commands.CancelSale;
using Sales.Application.Commands.CreateSale;
using Sales.Application.Common;
using Sales.Application.Queries.GetAllSales;
using Sales.Application.Queries.GetSaleById;
using Sales.Application.Responses;
using Sales.Domain.Entities;

namespace Sales.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SalesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        /// <summary>
        /// Criar uma nova venda recebendo um json...
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleCommand command)
        {
            var id = await _mediator.Send(command);

            //return CreatedAtAction(nameof(Create), new { id }, id);
            return CreatedAtAction(nameof(GetById), new { id }, ApiResponse<Guid>.Ok(id, "Sale created successfully."));
            //return CreatedAtAction(nameof(GetById), new { id }, new CreateSaleResponse { Id = id });
        }

        /// <summary>
        /// Listagem de Todas as Vendas
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllSalesQuery());

            return Ok(ApiResponse<IEnumerable<SaleResponse>>.Ok(result));
        }

        /// <summary>
        /// Buscar uma venda pelo GUID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetSaleByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(ApiResponse<SaleResponse>.Ok(result));
        }

        /// <summary>
        /// Cancelar uma venda pelo GUID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            await _mediator.Send(new CancelSaleCommand(id));

            return NoContent();
        }

        /// <summary>
        /// Cancelar um item da Venda pelo GUID da venda e do Item
        /// </summary>
        /// <param name="saleId"></param>
        /// <param name="itemId"></param>
        /// <returns></returns>
        [HttpPatch("{saleId:guid}/items/{itemId:guid}/cancel")]
        public async Task<IActionResult> CancelItem(Guid saleId, Guid itemId)
        {
            await _mediator.Send(new CancelItemCommand(saleId, itemId));

            return Ok("Item mark as Canceled Successfully.");

        }

        /// <summary>
        /// Poder adicionar mais itens á uma venda existente
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("{id:guid}/items")]
        public async Task<IActionResult> AddItems(Guid id, AddItemsToSaleCommand command)
        {
            command.SaleId = id;
            await _mediator.Send(command);
            return Ok($"Item added to Sale GUID {id}");
        }
    }
}
