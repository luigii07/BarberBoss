using CommomUtilitiesTest.Requests;
using Shouldly;
using System.Net;

namespace WebApi.Tests.Billings.Update;

public class UpdateBillingTest : BarberBossClassFixture
{
    private readonly string URI = "api/billings";
    private readonly string _token;
    private readonly string _billingId;

    public UpdateBillingTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
        _billingId = applicationFactory.Billing_Team_Member.GetId().ToString();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestBillingJsonBuilder.Build();

        var result = await DoPut(uri: $"{URI}/{_billingId}", request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }
}
