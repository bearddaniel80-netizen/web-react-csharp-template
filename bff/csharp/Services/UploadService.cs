using WebApp.Infrastructure;

namespace WebApp.Services;

public interface IUploadService
{
    Task<FastApiResult> UploadAsync(IFormFile file, string? description, CancellationToken ct = default);
}

public sealed class UploadService(FastApiClient fastApi) : IUploadService
{
    // Sends file METADATA as JSON (not the bytes), matching the original Node behavior.
    public Task<FastApiResult> UploadAsync(IFormFile file, string? description, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["filename"] = file.FileName,
            ["content_type"] = file.ContentType,
        };

        if (description is not null)
            body["description"] = description;

        return fastApi.PostAsync("/api/uploads", body, ct: ct);
    }
}
