using MediatR;

namespace Application.Features.Accounts.Commands.DeleteAccount;

public class DeleteAccountCommand : IRequest
{
    public int Id { get; init; }
}