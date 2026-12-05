using BarberBoss.Communication.Requests;
using CommomUtilitiesTest.Requests;
using Shouldly;
using System.Net;

namespace WebApi.Tests.Users.ChangePassword;

public class ChangePasswordTest : BarberBossClassFixture
{
    private const string URI = "api/users";
    private readonly string _token;
    private readonly string _email;
    private readonly string _password;

    public ChangePasswordTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
        _email = applicationFactory.User_Team_Member.GetEmail();
        _password = applicationFactory.User_Team_Member.GetPassword();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestChangePasswordJsonBuilder.Build();
        request.Password = _password;

        var result = await DoPatch(uri: URI, request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var loginRequest = new RequestLoginJson()
        {
            Email = _email,
            Password = _password
        };

        result = await DoPost(uri: "api/login", request: loginRequest);
        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        loginRequest.Password = request.NewPassword;

        result = await DoPost(uri: "api/login", request: loginRequest);
        result.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
