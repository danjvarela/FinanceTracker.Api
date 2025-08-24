using Domain.Enums;

namespace Application.Features.Categories.Queries.GetCategoryDetail;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
}