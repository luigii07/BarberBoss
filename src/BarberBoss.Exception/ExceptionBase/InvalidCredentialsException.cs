using System.Net;

namespace BarberBoss.Exception.ExceptionBase;

public class InvalidCredentialsException() : BarberBossException(ResourceErrorMessages.INVALID_CREDENTIALS)
{
    public override int StatusCode => (int)HttpStatusCode.Unauthorized;

    public override List<string> GetErrors() => [Message];
}
