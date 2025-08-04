using Domain.Entities;

namespace Application.Abstractions.Persistence;

public interface IAccountRepository : IAsyncRepository<Account>
{
}
