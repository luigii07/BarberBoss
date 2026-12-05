using BarberBoss.Application.UseCases.Users.Profile;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Users.Profile;

public class GetUserProfileUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var useCase = CreateUseCase(user);

        var result = await useCase.Execute();

        result.ShouldNotBeNull();
        result.Name.ShouldBe(user.Name);
        result.Email.ShouldBe(user.Email);
    }

    private static IGetUserProfileUseCase CreateUseCase(User user)
    {
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var mapper = MappingProfileBuilder.Build();

        var useCase = new GetUserProfileUseCase(
            loggedUser,
            mapper);

        return useCase;
    }
}
