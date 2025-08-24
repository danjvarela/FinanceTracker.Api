using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Commands.UpdateTransaction;

public class UpdateTransactionCommandHandler(
    IMapper mapper,
    ITransactionRepository transactionRepository,
    ICategoryRepository categoryRepository,
    IAccountRepository accountRepository) : IRequestHandler<UpdateTransactionCommand>
{
    private readonly IMapper _mapper = mapper;
    private readonly ITransactionRepository _transactionRepository = transactionRepository;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateTransactionCommandValidator();
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);
        if (!await _transactionRepository.TransactionExists(request.Id))
            throw new NotFoundException(nameof(Transaction), request.Id);
        if (!await _categoryRepository.CategoryExists(request.CategoryId))
            throw new NotFoundException(nameof(Category), request.CategoryId);
        if (!await _accountRepository.AccountExists(request.AccountId))
            throw new NotFoundException(nameof(Account), request.AccountId);

        var transaction = _mapper.Map<Transaction>(request);
        await _transactionRepository.UpdateAsync(transaction);
    }
}