using Domain.Enums;
using MediatR;

namespace Application.Features.Accounts.Commands.UpdateAccount;

public class UpdateAccountCommand : IRequest
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}