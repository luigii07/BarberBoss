using BarberBoss.Communication.Requests;
using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Tests.Users.Login;

public class LoginTest : BarberBossClassFixture
{
    private const string URI = "/api/login";
    private readonly string _email;
    private readonly string _password;

    public LoginTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _email = applicationFactory.User_Team_Member.GetEmail();
        _password = applicationFactory.User_Team_Member.GetPassword();
    }

    [Fact]
    public async Task Success()
    {
        var request = new RequestLoginJson
        {
            Email = _email,
            Password = _password
        };

        var result = await DoPost(uri: URI, request: request);
    
        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        responseData.RootElement.GetProperty("token").ToString().ShouldNotBeNullOrWhiteSpace();
    }
}
