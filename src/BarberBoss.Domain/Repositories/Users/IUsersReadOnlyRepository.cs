using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Users;

public interface IUsersReadOnlyRepository
{
    Task<User?> GetByEmail(string email);
    Task<bool> ExistUserWithEmail(string email);
}
