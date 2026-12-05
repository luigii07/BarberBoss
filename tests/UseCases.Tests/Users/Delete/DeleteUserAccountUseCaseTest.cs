using BarberBoss.Application.UseCases.Users.Delete;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Users.Delete;

public class DeleteUserAccountUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute();

        await act.ShouldNotThrowAsync();
    }

    private static IDeleteUserAccountUseCase CreateUseCase(User user)
    {
        var writeOnlyRepository = UsersWriteOnlyRepositoryBuilder.Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new DeleteUserAccountUseCase(
            writeOnlyRepository,
            loggedUser,
            unitOfWork);

        return useCase;
    }
}
