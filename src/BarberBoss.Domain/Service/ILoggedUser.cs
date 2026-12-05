using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Service;

public interface ILoggedUser
{
    Task<User> Get();
}
