using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Accounts.Commands.UpdateAccount;

public class UpdateAccountCommandHandler(IMapper mapper, IAccountRepository accountRepository)
    : IRequestHandler<UpdateAccountCommand>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task Handle(UpdateAccountCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new UpdateAccountCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);
        if (!await _accountRepository.AccountExists(request.Id))
            throw new NotFoundException(nameof(Account), request.Id);

        var account = _mapper.Map<Account>(request);
        await _accountRepository.UpdateAsync(account);
    }
}