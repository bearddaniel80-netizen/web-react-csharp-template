using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Routes;

public static class UploadRoutes
{
    public static IEndpointRouteBuilder MapUploadRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");

        group.MapPost("/uploads", async (
            IFormFile? file,
            [FromForm] string? description,
            IUploadService uploads,
            ILogger<IUploadService> logger,
            CancellationToken ct) =>
        {
            if (file is null)
                return Results.Json(new { error = "No file uploaded" }, statusCode: 400);

            try
            {
                return (await uploads.UploadAsync(file, description, ct)).ToHttpResult();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Upload failed");
                return Results.Json(new { error = "Upload failed" }, statusCode: 500);
            }
        })
        .DisableAntiforgery(); // required for IFormFile in minimal APIs

        return app;
    }
}
