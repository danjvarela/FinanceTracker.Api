using Application.Abstractions.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class GetTransactionsListQueryHandler(IMapper mapper, ITransactionRepository transactionRepository)
    : IRequestHandler<GetTransactionsListQuery, GetTransactionsListQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly ITransactionRepository _transactionRepository = transactionRepository;

    public async Task<GetTransactionsListQueryResponse> Handle(GetTransactionsListQuery request,
        CancellationToken cancellationToken)
    {
        var response = await _transactionRepository.GetFilteredTransactionsAsync(
            Search: request.Search,
            CategoryId: request.CategoryId,
            AccountId: request.AccountId,
            Type: request.Type,
            DateFrom: request.DateFrom,
            DateTo: request.DateTo,
            SortColumn: request.SortColumn,
            SortOrder: request.SortOrder,
            Page: request.Page,
            PageSize: request.PageSize
        );

        return new GetTransactionsListQueryResponse
        {
            Data = _mapper.Map<List<TransactionDto>>(response.Data),
            Page = response.Page,
            PageSize = response.PageSize,
            Total = response.Total
        };
    }
}
