using Application.Abstractions.Persistence;
using Application.Exceptions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Accounts.Commands.DeleteAccount;

public class DeleteAccountCommandHandler(IAccountRepository accountRepository)
    : IRequestHandler<DeleteAccountCommand>
{
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task Handle(DeleteAccountCommand request,
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.Id);

        if (account == null) throw new NotFoundException(nameof(Account), request.Id);

        await _accountRepository.DeleteAsync(account);
    }
}