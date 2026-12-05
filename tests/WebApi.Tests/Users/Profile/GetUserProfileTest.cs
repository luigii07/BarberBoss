using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Tests.Users.Profile;

public class GetUserProfileTest : BarberBossClassFixture
{
    private const string URI = "api/users";
    private readonly string _token;
    private readonly string _name;
    private readonly string _email;

    public GetUserProfileTest(CustomWebApplicationFactory applicationFactory): base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
        _name = applicationFactory.User_Team_Member.GetName();
        _email = applicationFactory.User_Team_Member.GetEmail();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(uri: URI, token: _token);

        var respondeBody = await result.Content.ReadAsStreamAsync();

        var respondeData = await JsonDocument.ParseAsync(respondeBody);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        respondeData.RootElement.GetProperty("name").ToString().ShouldBe(_name);
        respondeData.RootElement.GetProperty("email").ToString().ShouldBe(_email);
    }
}
