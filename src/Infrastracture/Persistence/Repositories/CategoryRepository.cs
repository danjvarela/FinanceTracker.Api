using Application.Abstractions.Persistence;
using Domain.Entities;

namespace Persistence.Repositories;

public class CategoryRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Category>(dbContext), ICategoryRepository
{

}
