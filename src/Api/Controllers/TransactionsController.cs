using Application.Features.Transactions.Commands.CreateTransaction;
using Application.Features.Transactions.Queries.GetTransactionDetail;
using Application.Features.Transactions.Queries.GetTransactionsList;
using Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionsController(IMediator mediator) : Controller
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("", Name = "GetAllTransactions")]
    [ProducesResponseType(typeof(GetTransactionsListQueryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetTransactionsListQueryResponse>> GetAllTransactions()
    {
        var dtos = await _mediator.Send(new GetTransactionsListQuery());
        return Ok(dtos);
    }

    [HttpGet("{id}", Name = "GetTransactionDetail")]
    [ProducesResponseType(typeof(GetTransactionDetailQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetTransactionDetailQueryResponse>> GetTransactionDetail(Guid id)
    {
        var getTransactionDetailQuery = new GetTransactionDetailQuery() { Id = id };
        return Ok(await _mediator.Send(getTransactionDetailQuery));
    }

    [HttpPost("", Name = "CreateTransaction")]
    [ProducesResponseType(typeof(CreateTransactionCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionCommand createTransactionCommand)
    {
        var dto = await _mediator.Send(createTransactionCommand);
        return CreatedAtAction(nameof(GetTransactionDetail), dto);
    }
}
