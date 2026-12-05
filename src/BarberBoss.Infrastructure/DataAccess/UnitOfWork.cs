using BarberBoss.Domain.Repositories;

namespace BarberBoss.Infrastructure.DataAccess;

public class UnitOfWork(MySqlDbContext dbContext) : IUnitOfWork
{
    private readonly MySqlDbContext _dbContext = dbContext;

    public async Task Commit()
    {
        await _dbContext.SaveChangesAsync();
    }
}
