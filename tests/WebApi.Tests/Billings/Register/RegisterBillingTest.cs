using CommomUtilitiesTest.Requests;
using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Tests.Billings.Register;

public class RegisterBillingTest : BarberBossClassFixture
{
    private const string URI = "api/billings";
    private readonly string _token;

    public RegisterBillingTest(CustomWebApplicationFactory applicationFactory): base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestBillingJsonBuilder.Build();

        var result = await DoPost(uri: URI, request: request, token: _token);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        result.StatusCode.ShouldBe(HttpStatusCode.Created);

        responseData.RootElement.GetProperty("serviceName").ToString().ShouldBe(request.ServiceName);
        responseData.RootElement.GetProperty("amount").GetDecimal().ShouldBe(request.Amount);
    }
}
