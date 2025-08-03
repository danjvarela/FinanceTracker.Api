using MediatR;

namespace Application.Features.Transactions;

public class GetTransactionDetailQuery : IRequest<TransactionDetailVm>
{
    public Guid Id { get; set; }
}
