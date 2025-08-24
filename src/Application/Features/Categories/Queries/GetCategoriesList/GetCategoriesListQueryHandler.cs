using Application.Abstractions.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Categories.Queries.GetCategoriesList;

public class GetCategoriesListQueryHandler(IMapper mapper, ICategoryRepository categoryRepository)
    : IRequestHandler<GetCategoriesListQuery, GetCategoriesListQueryResponse>
{
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<GetCategoriesListQueryResponse> Handle(GetCategoriesListQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _categoryRepository.ListAllAsync();

        return new GetCategoriesListQueryResponse
        {
            Data = _mapper.Map<List<CategoryDto>>(list)
        };
    }
}