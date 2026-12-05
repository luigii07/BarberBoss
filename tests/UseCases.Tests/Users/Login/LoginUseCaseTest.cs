using BarberBoss.Application.UseCases.Users.Login;
using BarberBoss.Application.UseCases.Users.Register;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Cryptography;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Token;
using Shouldly;

namespace UseCases.Tests.Users.Login;

public class LoginUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var request = RequestLoginJsonBuilder.Build();
        
        user.Email = request.Email;

        var useCase = CreateUseCase(user, request.Password);

        var result = await useCase.Execute(request);

        result.Token.ShouldNotBeNullOrWhiteSpace();
    }

    private static LoginUseCase CreateUseCase(User user, string password)
    {
        var usersReadOnlyRepository = new UsersReadOnlyRepositoryBuilder().GetByEmail(user);
        var passwordEncrypter = new PasswordEncrypterBuilder().Verify(password).Build();
        var jwtTokenGeneratorBuilder = JwtTokenGeneratorBuilder.Build();

        var useCase = new LoginUseCase(
            usersReadOnlyRepository.Build(),
            passwordEncrypter,
            jwtTokenGeneratorBuilder);

        return useCase;
    }
}
