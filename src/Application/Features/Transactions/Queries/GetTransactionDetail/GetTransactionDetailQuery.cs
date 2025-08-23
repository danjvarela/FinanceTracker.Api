using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQuery : IRequest<GetTransactionDetailQueryResponse>
{
    public Guid Id { get; set; }
}
