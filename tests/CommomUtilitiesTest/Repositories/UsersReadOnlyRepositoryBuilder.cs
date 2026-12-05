using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Users;
using Moq;

namespace CommomUtilitiesTest.Repositories;

public class UsersReadOnlyRepositoryBuilder
{
    private readonly Mock<IUsersReadOnlyRepository> _repository;

    public UsersReadOnlyRepositoryBuilder()
    {
        _repository = new Mock<IUsersReadOnlyRepository>();
    }

    public UsersReadOnlyRepositoryBuilder ExistUserWithEmail(string email)
    {
        _repository.Setup(repository => repository.ExistUserWithEmail(email)).ReturnsAsync(true);

        return this;
    }

    public UsersReadOnlyRepositoryBuilder GetByEmail(User user)
    {
        _repository.Setup(repository => repository.GetByEmail(user.Email)).ReturnsAsync(user);

        return this;
    }

    public IUsersReadOnlyRepository Build()
    {
        return _repository.Object;
    }
}
