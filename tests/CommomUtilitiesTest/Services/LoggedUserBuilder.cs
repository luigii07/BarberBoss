using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Service;
using Moq;

namespace CommomUtilitiesTest.Services;

public class LoggedUserBuilder
{
    private readonly Mock<ILoggedUser> _loggedUser;

    public LoggedUserBuilder()
    {
        _loggedUser = new Mock<ILoggedUser>();
    }

    public LoggedUserBuilder Get(User user)
    {
        _loggedUser.Setup(loggedUser => loggedUser.Get()).ReturnsAsync(user);

        return this;
    }

    public ILoggedUser Build()
    {
        return _loggedUser.Object;
    }
}
