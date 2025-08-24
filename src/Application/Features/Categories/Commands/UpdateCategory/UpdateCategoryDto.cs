using Domain.Enums;

namespace Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
}