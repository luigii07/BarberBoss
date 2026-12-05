using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Tests.Billings.GetById;

public class GetBillingByIdTest : BarberBossClassFixture
{
    private const string URI = "api/billings";
    private readonly string _token;
    private readonly Guid _billingId;

    public GetBillingByIdTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
        _billingId = applicationFactory.Billing_Team_Member.GetId();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet($"{URI}/{_billingId}", token: _token);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        responseData.RootElement.GetProperty("id").ToString().ShouldBe(_billingId.ToString());
    }
}
