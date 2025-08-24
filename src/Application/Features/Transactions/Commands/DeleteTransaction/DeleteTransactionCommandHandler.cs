using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Commands.DeleteTransaction;

public class DeleteTransactionCommandHandler(IMapper mapper, ITransactionRepository transactionRepository)
    : IRequestHandler<DeleteTransactionCommand>
{
    private readonly IMapper _mapper = mapper;
    private readonly ITransactionRepository _transactionRepository = transactionRepository;

    public async Task Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id);
        if (transaction == null) throw new NotFoundException(nameof(Transaction), request.Id);
        await _transactionRepository.DeleteAsync(transaction);
    }
}