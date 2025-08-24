using Domain.Enums;

namespace Application.Features.Categories.Queries.GetCategoriesList;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
}