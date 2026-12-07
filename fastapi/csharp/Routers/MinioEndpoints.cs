using WebApp.Models;
using WebApp.Security;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace WebApp.Routers;

public static class MinioEndpoints
{
    public static void MapMinioEndpoints(this WebApplication app)
    {
        var bucket = Environment.GetEnvironmentVariable("MINIO_BUCKET")
            ?? throw new InvalidOperationException("MINIO_BUCKET is required");

        IMinioClient minio = new MinioClient()
            .WithEndpoint("minio:9000")
            .WithCredentials(
                ApiKeyCheck.ReadSecret("minio_app_user"),
                ApiKeyCheck.ReadSecret("minio_app_password"))
            .WithSSL(false)
            .Build();

        // Generate presigned upload URL
        app.MapPost("/api/uploads", async (UploadUrlRequest file) =>
        {
            var extension = file.Filename.Contains('.')
                ? "." + file.Filename.Split('.').Last()
                : "";
            var objectName = $"{Guid.NewGuid()}{extension}";

            try
            {
                var url = await minio.PresignedPutObjectAsync(
                    new PresignedPutObjectArgs()
                        .WithBucket(bucket)
                        .WithObject(objectName)
                        .WithExpiry((int)TimeSpan.FromDays(1).TotalSeconds));

                return Results.Ok(new UploadUrlResponse(objectName, url));
            }
            catch (MinioException e)
            {
                Console.WriteLine(e.Message);
                return Results.Json(new { detail = e.Message }, statusCode: 500);
            }
        }).AddEndpointFilter(ApiKeyCheck.VerifyInternalKey);

        // Generate download URL
        app.MapGet("/api/downloads/{**objectName}", async (string objectName) =>
        {
            try
            {
                var url = await minio.PresignedGetObjectAsync(
                    new PresignedGetObjectArgs()
                        .WithBucket(bucket)
                        .WithObject(objectName)
                        .WithExpiry((int)TimeSpan.FromMinutes(10).TotalSeconds));

                return Results.Ok(new { url });
            }
            catch (MinioException e)
            {
                return Results.Json(new { detail = e.Message }, statusCode: 500);
            }
        });
    }
}