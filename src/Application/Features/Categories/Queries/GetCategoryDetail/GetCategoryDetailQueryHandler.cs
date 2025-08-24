using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.Queries.GetCategoryDetail;

public class GetCategoryDetailQueryHandler(IMapper mapper, ICategoryRepository categoryRepository)
    : IRequestHandler<GetCategoryDetailQuery, GetCategoryDetailQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public async Task<GetCategoryDetailQueryResponse> Handle(GetCategoryDetailQuery request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id);

        if (category == null) throw new NotFoundException(nameof(Category), request.Id);

        return new GetCategoryDetailQueryResponse { Data = _mapper.Map<CategoryDto>(category) };
    }
}