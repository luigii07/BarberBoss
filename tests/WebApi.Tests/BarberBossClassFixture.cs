using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace WebApi.Tests;

public class BarberBossClassFixture(CustomWebApplicationFactory applicationFactory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient = applicationFactory.CreateClient();

    protected async Task<HttpResponseMessage> DoPost(
        string uri,
        object request,
        string? token = null,
        string culture = "en")
    {
        AuthorizeRequest(token);
        ChangeCultureInfo(culture);

        return await _httpClient.PostAsJsonAsync(uri, request);
    }

    protected async Task<HttpResponseMessage> DoGet(
        string uri,
        string? token = null,
        string culture = "en")
    {
        AuthorizeRequest(token);
        ChangeCultureInfo(culture);

        return await _httpClient.GetAsync(uri);
    }

    protected async Task<HttpResponseMessage> DoPut(
        string uri,
        object request,
        string? token = null,
        string culture = "en")
    {
        AuthorizeRequest(token);
        ChangeCultureInfo(culture);

        return await _httpClient.PutAsJsonAsync(uri, request);
    }

    protected async Task<HttpResponseMessage> DoPatch(
        string uri,
        object request,
        string? token = null,
        string culture = "en")
    {
        AuthorizeRequest(token);
        ChangeCultureInfo(culture);

        return await _httpClient.PatchAsJsonAsync(uri, request);
    }

    protected async Task<HttpResponseMessage> DoDelete(
        string uri,
        string? token = null,
        string culture = "en")
    {
        AuthorizeRequest(token);
        ChangeCultureInfo(culture);

        return await _httpClient.DeleteAsync(uri);
    }

    private void ChangeCultureInfo(string culture)
    {
        _httpClient.DefaultRequestHeaders.AcceptLanguage.Clear();
        _httpClient.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue(culture));
    }

    private void AuthorizeRequest(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return;

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
