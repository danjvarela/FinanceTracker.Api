using Application.Abstractions.Persistence;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class CategoryRepository(FinanceTrackerApiDbContext dbContext)
    : BaseRepository<Category>(dbContext), ICategoryRepository
{
    private readonly FinanceTrackerApiDbContext _dbContext = dbContext;

    public async Task<bool> CategoryWithNameAndTypeExists(string name, TransactionType type)
    {
        return await _dbContext.Categories.AnyAsync(c =>
            EF.Functions.Like(c.Name.ToUpper(), name.ToUpper()) && c.Type == type);
    }

    public async Task<bool> CategoryExists(Guid id)
    {
        return await _dbContext.Categories.AnyAsync(c => c.Id == id); 
    }
}