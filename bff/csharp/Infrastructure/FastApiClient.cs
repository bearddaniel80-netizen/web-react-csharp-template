using System.Net.Http.Json;
using System.Text.Json;

namespace WebApp.Infrastructure;

public sealed record FastApiResult(int Status, bool Ok, object? Data);

/// <summary>
/// Thin typed HttpClient for FastAPI. Knows nothing about specific endpoints;
/// base address, X-Internal-Key and Accept are configured in AddFastApi().
/// </summary>
public sealed class FastApiClient(HttpClient http)
{
    public Task<FastApiResult> GetAsync(
        string path,
        object? body = null,
        IDictionary<string, string>? headers = null,
        CancellationToken ct = default) =>
        SendAsync(HttpMethod.Get, path, body, headers, ct);

    public Task<FastApiResult> PostAsync(
        string path,
        object? body = null,
        IDictionary<string, string>? headers = null,
        CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, path, body, headers, ct);

    private async Task<FastApiResult> SendAsync(
        HttpMethod method,
        string path,
        object? body,
        IDictionary<string, string>? headers,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);

        if (body is not null)
            request.Content = JsonContent.Create(body);

        if (headers is not null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value);

        using var response = await http.SendAsync(request, ct);
        return await ParseResponseAsync(response, ct);
    }

    private static async Task<FastApiResult> ParseResponseAsync(
        HttpResponseMessage response, CancellationToken ct)
    {
        object? data;
        var mediaType = response.Content.Headers.ContentType?.MediaType;

        if (mediaType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
            data = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        else
            data = await response.Content.ReadAsStringAsync(ct);

        return new FastApiResult((int)response.StatusCode, response.IsSuccessStatusCode, data);
    }
}
