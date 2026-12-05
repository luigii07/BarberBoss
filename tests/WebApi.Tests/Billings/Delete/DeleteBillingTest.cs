using BarberBoss.Exception;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;
using WebApi.Tests.InlineData;

namespace WebApi.Tests.Billings.Delete;

public class DeleteBillingTest : BarberBossClassFixture
{
    private const string URI = "api/billings";
    private readonly string _token;
    private readonly Guid _billingId;

    public DeleteBillingTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Team_Member.GetToken();
        _billingId = applicationFactory.Billing_Team_Member.GetId();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoDelete(uri: $"{URI}/{_billingId}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        result = await DoGet(uri: $"{URI}/{_billingId}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Billing_Not_Found(string culture)
    {
        var result = await DoDelete(uri: $"{URI}/{Guid.NewGuid()}", token: _token, culture: culture);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement.GetProperty("errorMessages").EnumerateArray();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("BILLING_NOT_FOUND", new CultureInfo(culture));

        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        errors.ShouldHaveSingleItem();
        errors.ShouldContain(e => e.ToString()! == expectedMessage);
    }
}
