using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Users;
using BarberBoss.Domain.Security.Cryptography;
using BarberBoss.Domain.Security.Token;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Users.Login;

public class LoginUseCase(
    IUsersReadOnlyRepository readOnlyRepository,
    IPasswordEncrypter passwordEncrypter,
    IAccessTokenGenerator accessTokenGenerator) : ILoginUseCase
{
    private readonly IUsersReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly IPasswordEncrypter _passwordEncrypter = passwordEncrypter;
    private readonly IAccessTokenGenerator _accessTokenGenerator = accessTokenGenerator;

    public async Task<ResponseLoginJson> Execute(RequestLoginJson request)
    {
        var user = await _readOnlyRepository.GetByEmail(request.Email);

        if (user is null)
        {
            throw new InvalidCredentialsException();
        }

        var isValidPassword = _passwordEncrypter.Verify(request.Password, user.Password);

        if (isValidPassword is false)
        {
            throw new InvalidCredentialsException();
        }

        var response = new ResponseLoginJson
        {
            Token = _accessTokenGenerator.Generate(user)
        };

        return response;
    }
}
