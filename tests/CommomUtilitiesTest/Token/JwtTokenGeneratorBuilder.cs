using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Security.Token;
using Moq;

namespace CommomUtilitiesTest.Token;

public class JwtTokenGeneratorBuilder
{
    public static IAccessTokenGenerator Build()
    {
        var mock = new Mock<IAccessTokenGenerator>();

        mock.Setup(accessTokenGenerator => accessTokenGenerator.Generate(It.IsAny<User>())).Returns("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9");

        return mock.Object;
    }
}
