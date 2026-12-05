using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Tests.Billings.GetAll;

public class GetAllBillingsTest : BarberBossClassFixture
{
    private const string URI = "api/billings";
    private readonly string _token;

    public GetAllBillingsTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(uri: URI, token: _token);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        responseData.RootElement.GetProperty("billings").EnumerateArray().ShouldNotBeEmpty();
    }
}
