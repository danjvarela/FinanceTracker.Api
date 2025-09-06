using MediatR;

namespace Application.Features.Categories.Queries.GetCategoryDetail;

public class GetCategoryDetailQuery : IRequest<GetCategoryDetailQueryResponse>
{
    public int Id { get; set; }
}