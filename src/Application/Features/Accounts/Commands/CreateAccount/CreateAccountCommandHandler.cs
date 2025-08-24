using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommandHandler(IMapper mapper, IAccountRepository accountRepository)
    : IRequestHandler<CreateAccountCommand, CreateAccountCommandResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task<CreateAccountCommandResponse> Handle(CreateAccountCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new CreateAccountCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);
        if (await _accountRepository.AccountWithNameExists(request.Name))
            throw new ConflictException(nameof(Account));

        var account = _mapper.Map<Account>(request);
        account = await _accountRepository.AddAsync(account);
        return new CreateAccountCommandResponse { Data = _mapper.Map<AccountDto>(account) };
    }
}