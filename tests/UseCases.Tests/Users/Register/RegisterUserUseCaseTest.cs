using BarberBoss.Application.UseCases.Users.Register;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Cryptography;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Token;
using Shouldly;

namespace UseCases.Tests.Users.Register;

public class RegisterUserUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var useCase = CreateUseCase();

        var result = await useCase.Execute(request);

        result.ShouldNotBeNull();
        result.Name.ShouldBe(request.Name);
        result.Token.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Error_Name_Empty()
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var useCase = CreateUseCase();

        request.Name = string.Empty;

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().ShouldHaveSingleItem();
        result.GetErrors().ShouldContain(ResourceErrorMessages.NAME_EMPTY);
    }


    [Fact]
    public async Task Error_Email_Already_Exists()
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var useCase = CreateUseCase(request.Email);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().ShouldHaveSingleItem();
        result.GetErrors().ShouldContain(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED);
    }

    private static RegisterUserUseCase CreateUseCase(string? email = null)
    {
        var usersReadOnlyRepository = new UsersReadOnlyRepositoryBuilder();
        var usersWriteOnlyRepository = UsersWriteOnlyRepositoryBuilder.Build();
        var unitOfWorkBuilder = UnitOfWorkBuilder.Build();
        var passwordEncrypter = new PasswordEncrypterBuilder().Build();
        var jwtTokenGeneratorBuilder = JwtTokenGeneratorBuilder.Build();
        var mapper = MappingProfileBuilder.Build();

        if (email is not null)
        {
            usersReadOnlyRepository.ExistUserWithEmail(email);
        }

        var useCase = new RegisterUserUseCase(
            usersReadOnlyRepository.Build(),
            usersWriteOnlyRepository,
            unitOfWorkBuilder,
            passwordEncrypter,
            jwtTokenGeneratorBuilder,
            mapper);

        return useCase;
    }
}
