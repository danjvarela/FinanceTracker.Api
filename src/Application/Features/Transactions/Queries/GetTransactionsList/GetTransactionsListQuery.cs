using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class GetTransactionsListQuery : IRequest<List<TransactionListVm>>
{
}
