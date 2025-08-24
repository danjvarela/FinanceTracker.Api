using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, CreateCategoryCommandResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public async Task<CreateCategoryCommandResponse> Handle(CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        CreateCategoryCommandValidator validator = new();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);
        if (await _categoryRepository.CategoryWithNameAndTypeExists(request.Name, request.Type))
            throw new ConflictException(nameof(Category));

        var category = _mapper.Map<Category>(request);
        category = await _categoryRepository.AddAsync(category);
        return new CreateCategoryCommandResponse { Data = _mapper.Map<CategoryDto>(category) };
    }
}