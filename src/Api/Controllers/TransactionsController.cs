using Application.Features.Transactions.Commands.CreateTransaction;
using Application.Features.Transactions.Commands.DeleteTransaction;
using Application.Features.Transactions.Commands.UpdateTransaction;
using Application.Features.Transactions.Queries.GetTransactionDetail;
using Application.Features.Transactions.Queries.GetTransactionsList;
using Domain.Common.Responses;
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
    public async Task<IActionResult> GetAllTransactions()
    {
        var request = new GetTransactionsListQuery();
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpGet("{id}", Name = "GetTransactionDetail")]
    [ProducesResponseType(typeof(GetTransactionDetailQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransactionDetails(Guid id)
    {
        var request = new GetTransactionDetailQuery { Id = id };
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpPost("", Name = "CreateTransaction")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionCommand createTransactionCommand)
    {
        var response = await _mediator.Send(createTransactionCommand);
        return CreatedAtAction(nameof(GetTransactionDetails), new { id = response.Data.Id }, response);
    }

    [HttpPut("{id}", Name = "UpdateTransaction")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateTransaction(Guid id,
        [FromBody] UpdateTransactionDto updateTransactionDto)
    {
        var request = new UpdateTransactionCommand
        {
            Id = id,
            Description = updateTransactionDto.Description,
            Amount = updateTransactionDto.Amount,
            Date = updateTransactionDto.Date,
            AccountId = updateTransactionDto.AccountId,
            CategoryId = updateTransactionDto.CategoryId,
            Type = updateTransactionDto.Type
        };
        await _mediator.Send(request);
        return NoContent();
    }

    [HttpDelete("{id}", Name = "DeleteTransaction")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTransaction(Guid id)
    {
        var request = new DeleteTransactionCommand { Id = id };
        await _mediator.Send(request);
        return NoContent();
    }
}