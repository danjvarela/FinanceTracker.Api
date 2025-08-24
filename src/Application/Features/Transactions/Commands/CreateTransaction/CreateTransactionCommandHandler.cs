using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandHandler(
    IMapper mapper,
    ITransactionRepository transactionRepository,
    ICategoryRepository categoryRepository,
    IAccountRepository accountRepository) : IRequestHandler<CreateTransactionCommand, CreateTransactionCommandResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly ITransactionRepository _transactionRepository = transactionRepository;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task<CreateTransactionCommandResponse> Handle(CreateTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new CreateTransactionCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        var account = await _accountRepository.GetByIdAsync(request.AccountId);

        if (category == null) throw new NotFoundException(nameof(Category).ToLower(), request.CategoryId);
        if (account == null) throw new NotFoundException(nameof(Account).ToLower(), request.CategoryId);

        var transaction = _mapper.Map<Transaction>(request);
        transaction = await _transactionRepository.AddAsync(transaction);

        return new CreateTransactionCommandResponse
        {
            Data = _mapper.Map<TransactionDto>(transaction)
        };
    }
}