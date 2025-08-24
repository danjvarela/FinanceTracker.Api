using MediatR;

namespace Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommand : IRequest<CreateAccountCommandResponse>
{
    public string Name { get; set; } = string.Empty;
}