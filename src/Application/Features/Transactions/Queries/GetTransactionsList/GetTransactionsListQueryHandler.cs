using Application.Abstractions.Persistence;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class GetTransactionsListQueryHandler(IMapper mapper, IAsyncRepository<Transaction> transactionRepository) : IRequestHandler<GetTransactionsListQuery, List<TransactionListVm>>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAsyncRepository<Transaction> _transactionRepository = transactionRepository;

    public async Task<List<TransactionListVm>> Handle(GetTransactionsListQuery request, CancellationToken cancellationToken)
    {
        var allTransactions = (await _transactionRepository.ListAllAsync()).OrderBy(x => x.Date);
        return _mapper.Map<List<TransactionListVm>>(allTransactions);
    }
}
