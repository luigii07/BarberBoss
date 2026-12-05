using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Pagination;
using BarberBoss.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;

public class BillingsRepository(MySqlDbContext dbContext) : IBillingsWriteOnlyRepository, IBillingsReadOnlyRepository, IBillingsUpdateOnlyRepository
{
    private readonly MySqlDbContext _dbContext = dbContext;

    public async Task Add(Billing billing)
    {
        await _dbContext.Billings.AddAsync(billing);
    }

    public async Task<PaginationResult<Billing>> GetAll(User user, PaginationParams paginationParams)
    {
        var query = _dbContext.Billings
            .AsNoTracking()
            .Where(billing => billing.UserId == user.Id);

        var totalRecords = await query.CountAsync();

        var items = await query
            .OrderByDescending(billing => billing.Date)
            .ThenBy(billing => billing.Id)
            .Skip((paginationParams.Page - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync();

        return new PaginationResult<Billing>
        {
            Items = items,
            Page = paginationParams.Page,
            PageSize = paginationParams.PageSize,
            TotalPages = (totalRecords + paginationParams.PageSize - 1) / paginationParams.PageSize,
            TotalRecords = totalRecords
        };
    }

    async Task<Billing?> IBillingsReadOnlyRepository.GetById(User user, string billingId)
    {
        return await _dbContext.Billings
            .AsNoTracking()
            .FirstOrDefaultAsync(billing => billing.Id == Guid.Parse(billingId) && billing.UserId == user.Id);
    }

    async Task<Billing?> IBillingsUpdateOnlyRepository.GetById(Guid id, User user)
    {
        return await _dbContext.Billings
            .FirstOrDefaultAsync(billing => billing.Id == id && billing.UserId == user.Id);
    }

    public void Update(Billing billing)
    {
        _dbContext.Billings.Update(billing);
    }

    public void Delete(Billing billing)
    {
        _dbContext.Billings.Remove(billing);
    }

    public async Task<List<Billing>> FilterByMonth(User user, DateOnly date)
    {
        var startDate = new DateOnly(year: date.Year, month: date.Month, day: date.Day);

        var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);
        var endDate = new DateOnly(year: date.Year, month: date.Month, day: daysInMonth);

        return await _dbContext
            .Billings
            .Where(billing => billing.Date >= startDate
                && billing.Date <= endDate
                && billing.UserId == user.Id
                && billing.Status == Status.Paid)
            .OrderBy(billing => billing.Date)
            .ToListAsync();
    }
}
