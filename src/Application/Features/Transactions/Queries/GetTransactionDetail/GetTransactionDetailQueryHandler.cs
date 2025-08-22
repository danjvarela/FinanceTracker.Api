using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQueryHandler(IMapper mapper, IAsyncRepository<Transaction> transactionRepository) : IRequestHandler<GetTransactionDetailQuery, TransactionDetailVm>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAsyncRepository<Transaction> _transactionRepository = transactionRepository;

    public async Task<TransactionDetailVm> Handle(GetTransactionDetailQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id);

        if (transaction == null)
        {
            throw new NotFoundException(nameof(transaction), request.Id);
        }

        return _mapper.Map<TransactionDetailVm>(transaction);
    }
}
