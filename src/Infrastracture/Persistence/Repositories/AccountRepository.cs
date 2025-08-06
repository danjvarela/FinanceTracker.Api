using Application.Abstractions.Persistence;
using Domain.Entities;

namespace Persistence.Repositories;

public class AccountRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Account>(dbContext), IAccountRepository
{

}
