using CommomUtilitiesTest.Requests;
using Shouldly;
using System.Net;

namespace WebApi.Tests.Users.Update;

public class UpdateUserTest : BarberBossClassFixture
{
    private const string URI = "api/users";
    private readonly string _token;

    public UpdateUserTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestUpdateUserJsonBuilder.Build();

        var result = await DoPut(uri: URI, request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }
}
