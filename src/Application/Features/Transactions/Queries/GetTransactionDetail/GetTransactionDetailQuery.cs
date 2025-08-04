using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQuery : IRequest<TransactionDetailVm>
{
    public Guid Id { get; set; }
}
