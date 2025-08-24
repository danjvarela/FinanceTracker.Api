using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository)
    : IRequestHandler<UpdateCategoryCommand>
{
    private readonly IMapper _mapper = mapper;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public async Task Handle(UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new UpdateCategoryCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) throw new ValidationException(validationResult);
        if (!await _categoryRepository.CategoryExists(request.Id))
            throw new NotFoundException(nameof(Category), request.Id);

        var category = _mapper.Map<Category>(request);
        await _categoryRepository.UpdateAsync(category);
    }
}