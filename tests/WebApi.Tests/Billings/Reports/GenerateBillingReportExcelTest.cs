using Shouldly;
using System.Net;

namespace WebApi.Tests.Billings.Reports;

public class GenerateBillingReportExcelTest : BarberBossClassFixture
{
    private const string URI = "api/reports/excel";
    private readonly string _token;
    private readonly DateOnly _date;

    public GenerateBillingReportExcelTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {
        _token = applicationFactory.User_Admin.GetToken();
        _date = applicationFactory.Billing_Admin.GetDate();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(uri: $"{URI}/?month={_date:yyyy-MM-dd}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
