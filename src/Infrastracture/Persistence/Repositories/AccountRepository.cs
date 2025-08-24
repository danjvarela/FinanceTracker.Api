using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class AccountRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Account>(dbContext), IAccountRepository
{
    private readonly FinanceTrackerApiDbContext _dbContext = dbContext;
    public async Task<bool> AccountWithNameExists(string name)
    {
        return await _dbContext.Accounts.AnyAsync(a =>
            EF.Functions.Like(a.Name.ToUpper(), name.ToUpper()));
    }

    public async Task<bool> AccountExists(Guid id)
    {
        return await _dbContext.Accounts.AnyAsync(a => a.Id == id);
    }
}
