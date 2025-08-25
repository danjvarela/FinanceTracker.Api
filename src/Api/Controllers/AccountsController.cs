using Application.Features.Accounts.Commands.CreateAccount;
using Application.Features.Accounts.Commands.UpdateAccount;
using Application.Features.Accounts.Queries.GetAccountsList;
using Application.Features.Accounts.Queries.GetAccountDetail;
using Domain.Common.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountsController(IMediator mediator) : Controller
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{id}", Name = "GetAccountDetails")]
    [ProducesResponseType(typeof(GetAccountDetailQueryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountDetails(Guid id)
    {
        var getAccountDetailQuery = new GetAccountDetailQuery { Id = id };
        var response = await _mediator.Send(getAccountDetailQuery);
        return Ok(response);
    }
    
    [HttpGet("", Name = "GetAllAccounts")]
    [ProducesResponseType(typeof(GetAccountsListQueryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAccounts()
    {
        var response = await _mediator.Send(new GetAccountsListQuery());
        return Ok(response);
    }

    [HttpPost("", Name = "CreateAccount")]
    [ProducesResponseType(typeof(CreateAccountCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand createAccountCommand)
    {
        var response = await _mediator.Send(createAccountCommand);
        return CreatedAtAction(nameof(GetAccountDetails), new { id = response.Data.Id }, response);
    }

    [HttpPut("{id}", Name = "UpdateAccount")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] UpdateAccountDto updateAccountDto)
    {
        var command = new UpdateAccountCommand() {Id = id, Name = updateAccountDto.Name};
        await _mediator.Send(command);
        return NoContent();
    }
}
