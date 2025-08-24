using MediatR;

namespace Application.Features.Accounts.Commands.DeleteAccount;

public class DeleteAccountCommand : IRequest
{
    public Guid Id { get; init; }
}