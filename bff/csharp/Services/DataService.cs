using WebApp.Infrastructure;

namespace WebApp.Services;

public interface IDataService
{
    Task<FastApiResult> GetDataAsync(CancellationToken ct = default);
}

public sealed class DataService(FastApiClient fastApi) : IDataService
{
    public Task<FastApiResult> GetDataAsync(CancellationToken ct = default) =>
        fastApi.GetAsync("/api/data", ct: ct);

    // Dynamic-path example:
    // public Task<FastApiResult> GetItemAsync(string id, CancellationToken ct = default) =>
    //     fastApi.GetAsync($"/api/items/{Uri.EscapeDataString(id)}", ct: ct);
}
