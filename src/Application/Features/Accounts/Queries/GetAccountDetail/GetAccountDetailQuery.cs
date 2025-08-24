using MediatR;

namespace Application.Features.Accounts.Queries.GetAccountDetail;

public class GetAccountDetailQuery : IRequest<GetAccountDetailQueryResponse>
{
    public Guid Id { get; set; }
}