using BarberBoss.Domain.Security.Cryptography;
using Moq;

namespace CommomUtilitiesTest.Cryptography;

public class PasswordEncrypterBuilder
{
    private readonly Mock<IPasswordEncrypter> _encrypter;

    public PasswordEncrypterBuilder()
    {
        _encrypter = new Mock<IPasswordEncrypter>();

        _encrypter
            .Setup(passwordEncrypter => passwordEncrypter.Encrypt(It.IsAny<string>()))
            .Returns("!ds2qwA$55sfFCafDLsad683#6s5ac32");
    }

    public PasswordEncrypterBuilder Verify(string password)
    {
        _encrypter
            .Setup(encrypter => encrypter.Verify(password, It.IsAny<string>()))
            .Returns(true);
            
        return this;
    }

    public IPasswordEncrypter Build()
    {
        return _encrypter.Object;
    }
}
