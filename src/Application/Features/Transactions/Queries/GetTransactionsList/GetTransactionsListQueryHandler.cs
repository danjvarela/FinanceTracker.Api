using Application.Abstractions.Persistence;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class GetTransactionsListQueryHandler(IMapper mapper, IAsyncRepository<Transaction> transactionRepository)
    : IRequestHandler<GetTransactionsListQuery, GetTransactionsListQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAsyncRepository<Transaction> _transactionRepository = transactionRepository;

    public async Task<GetTransactionsListQueryResponse> Handle(GetTransactionsListQuery request,
        CancellationToken cancellationToken)
    {
        var allTransactions = (await _transactionRepository.ListAllAsync()).OrderBy(x => x.Date);
        return new GetTransactionsListQueryResponse
        {
            Data = _mapper.Map<List<TransactionDto>>(allTransactions)
        };
    }
}