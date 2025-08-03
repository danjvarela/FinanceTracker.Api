using MediatR;

namespace Application.Features.Transactions;

public class GetTransactionsListQuery : IRequest<List<TransactionListVm>>
{
}
