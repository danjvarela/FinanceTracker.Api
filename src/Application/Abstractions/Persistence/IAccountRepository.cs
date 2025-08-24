using Domain.Entities;

namespace Application.Abstractions.Persistence;

public interface IAccountRepository : IAsyncRepository<Account>
{
    public Task<bool> AccountWithNameExists(string name);
    public Task<bool> AccountExists(Guid id);
}
