using BarberBoss.Application.UseCases.Users.Update;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Users.Update;

public class UpdateUserUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var request = RequestUpdateUserJsonBuilder.Build();

        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute(request);

        await act.ShouldNotThrowAsync();

        user.Name.ShouldBe(request.Name);
        user.Email.ShouldBe(request.Email);
    }

    [Fact]
    public async Task Email_Already_Exists()
    {
        var user = UserBuilder.Build();
        var request = RequestUpdateUserJsonBuilder.Build();

        var useCase = CreateUseCase(user, request.Email);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().ShouldHaveSingleItem().ShouldContain(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED);
    }

    private static IUpdateUserUseCase CreateUseCase(User user, string? email = null)
    {
        var updateOnlyRepository = new UsersUpdateOnlyRepositoryBuilder().GetById(user).Build();
        var readOnlyRepository = new UsersReadOnlyRepositoryBuilder();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        if (string.IsNullOrWhiteSpace(email) is false)
        {
            readOnlyRepository.ExistUserWithEmail(email);
        }

        var useCase = new UpdateUserUseCase(
            updateOnlyRepository,
            readOnlyRepository.Build(),
            loggedUser,
            unitOfWork);

        return useCase;
    }
}
