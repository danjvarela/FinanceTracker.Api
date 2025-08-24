using MediatR;

namespace Application.Features.Categories.Queries.GetCategoryDetail;

public class GetCategoryDetailQuery : IRequest<GetCategoryDetailQueryResponse>
{
    public Guid Id { get; set; }
}