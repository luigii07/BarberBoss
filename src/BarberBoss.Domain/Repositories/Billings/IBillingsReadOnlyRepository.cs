using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Pagination;

namespace BarberBoss.Domain.Repositories.Billings;

public interface IBillingsReadOnlyRepository
{
    Task<Billing?> GetById(User user, string billingId);
    Task<PaginationResult<Billing>> GetAll(User user, PaginationParams paginationParams);
    Task<List<Billing>> FilterByMonth(User user, DateOnly date);
}
