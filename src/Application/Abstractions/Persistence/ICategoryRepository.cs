using Domain.Entities;

namespace Application.Abstractions.Persistence;

public interface ICategoryRepository : IAsyncRepository<Category>
{
}
