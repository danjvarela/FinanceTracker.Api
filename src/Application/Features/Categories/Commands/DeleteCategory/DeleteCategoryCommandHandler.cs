using Application.Abstractions.Persistence;
using Application.Exceptions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<DeleteCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public async Task Handle(DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id);

        if (category == null) throw new NotFoundException(nameof(Category), request.Id);

        await _categoryRepository.DeleteAsync(category);
    }
}