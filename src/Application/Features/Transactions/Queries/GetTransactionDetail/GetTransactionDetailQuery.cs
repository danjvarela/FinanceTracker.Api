using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQuery : IRequest<GetTransactionDetailQueryResponse>
{
    public int Id { get; set; }
}