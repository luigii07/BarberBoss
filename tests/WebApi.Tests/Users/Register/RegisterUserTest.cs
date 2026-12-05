using BarberBoss.Exception;
using CommomUtilitiesTest.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;
using WebApi.Tests.InlineData;

namespace WebApi.Tests.Users.Register;

public class RegisterUserTest : BarberBossClassFixture
{
    private const string URI = "api/users";

    public RegisterUserTest(CustomWebApplicationFactory applicationFactory) : base(applicationFactory)
    {        
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestRegisterUserJsonBuilder.Build();

        var result = await DoPost(uri: URI, request: request);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        result.StatusCode.ShouldBe(HttpStatusCode.Created);

        responseData.RootElement.GetProperty("name").ToString().ShouldBe(request.Name);
        responseData.RootElement.GetProperty("token").ToString().ShouldNotBeNullOrWhiteSpace();
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Name_Empry(string culture)
    {
        var request = RequestRegisterUserJsonBuilder.Build();

        request.Name = string.Empty;

        var result = await DoPost(uri: URI, request: request, culture: culture);

        var responseBody = await result.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement.GetProperty("errorMessages").EnumerateArray();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("NAME_EMPTY", new CultureInfo(culture));

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        errors.ShouldHaveSingleItem();
        errors.ShouldContain(error => error.GetString()!.Equals(expectedMessage));
    }
}
