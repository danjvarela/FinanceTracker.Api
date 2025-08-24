using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions.Persistence;

public interface ICategoryRepository : IAsyncRepository<Category>
{
    public Task<bool> CategoryWithNameAndTypeExists(string name, TransactionType type);
    public Task<bool> CategoryExists(Guid id);
}