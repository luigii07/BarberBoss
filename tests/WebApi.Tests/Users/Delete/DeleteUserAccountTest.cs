using Shouldly;
using System.Net;

namespace WebApi.Tests.Users.Delete;

public class DeleteUserAccountTest : BarberBossClassFixture
{
    private const string URI = "api/users";
    private readonly string _token;

    public DeleteUserAccountTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoDelete(uri: URI, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }
}
