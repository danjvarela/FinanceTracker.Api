using Application.Features.Transactions.Queries.GetTransactionDetail;
using Application.Features.Transactions.Queries.GetTransactionsList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionsController(IMediator mediator) : Controller
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("", Name = "GetAllTransactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAllTransactions()
    {
        var dtos = await _mediator.Send(new GetTransactionsListQuery());
        return Ok(dtos);
    }

    [HttpGet("{id}", Name = "GetTransactionDetail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDetailVm>> GetTransactionDetail(Guid id)
    {
        var getTransactionDetailQuery = new GetTransactionDetailQuery() { Id = id };
        return Ok(await _mediator.Send(getTransactionDetailQuery));
    }
}
