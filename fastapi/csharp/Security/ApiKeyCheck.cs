using System.Security.Cryptography;
using System.Text;

namespace WebApp.Security;

public static class ApiKeyCheck
{
    public static string ReadSecret(string name)
    {
        var path = $"/run/secrets/{name}";
        if (File.Exists(path))
            return File.ReadAllText(path).Trim();

        // Local development outside Docker
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException($"Missing secret: {name}");
    }

    private static readonly string InternalApiKey = ReadSecret("fastapi_internal_key");

    // Endpoint filter equivalent of verify_internal_key
    public static async ValueTask<object?> VerifyInternalKey(
        EndpointFilterInvocationContext ctx,
        EndpointFilterDelegate next)
    {
        var provided = ctx.HttpContext.Request.Headers["X-Internal-Key"].ToString();

        var a = Encoding.UTF8.GetBytes(provided);
        var b = Encoding.UTF8.GetBytes(InternalApiKey);

        // FixedTimeEquals returns false for differing lengths
        if (!CryptographicOperations.FixedTimeEquals(a, b))
            return Results.Json(new { detail = "Forbidden" }, statusCode: 403);

        return await next(ctx);
    }
}