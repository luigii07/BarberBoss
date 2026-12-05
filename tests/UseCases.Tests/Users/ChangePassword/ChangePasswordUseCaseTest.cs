using BarberBoss.Application.UseCases.Users.ChangePassword;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Cryptography;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Users.ChangePassword;

public class ChangePasswordUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var request = RequestChangePasswordJsonBuilder.Build();
        request.Password = user.Password;

        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute(request);

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_CurrentPassword_Different()
    {
        var user = UserBuilder.Build();

        var request = RequestChangePasswordJsonBuilder.Build();

        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().ShouldHaveSingleItem().ShouldContain(ResourceErrorMessages.PASSWORD_DIFFERENT_CURRENT_PASSWORD);
    }

    private static IChangePasswordUseCase CreateUseCase(User user)
    {
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var passwordEncrypter = new PasswordEncrypterBuilder().Verify(user.Password).Build();
        var updateOnlyRepository = new UsersUpdateOnlyRepositoryBuilder().GetById(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new ChangePasswordUseCase(
            loggedUser,
            passwordEncrypter,
            updateOnlyRepository,
            unitOfWork);

        return useCase;
    }
}
