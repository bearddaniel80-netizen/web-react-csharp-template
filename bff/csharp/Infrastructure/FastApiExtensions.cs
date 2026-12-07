namespace WebApp.Infrastructure;

public static class FastApiExtensions
{
    public static IServiceCollection AddFastApi(this IServiceCollection services)
    {
        var baseUrl = Environment.GetEnvironmentVariable("FASTAPI_URL")
            ?? throw new InvalidOperationException("FASTAPI_URL is not set");
        var internalKey = ReadSecret("fastapi_internal_key");

        services.AddHttpClient<FastApiClient>(c =>
        {
            c.BaseAddress = new Uri(baseUrl);
            c.DefaultRequestHeaders.Add("X-Internal-Key", internalKey);
            c.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        return services;
    }

    private static string ReadSecret(string name)
    {
        var path = $"/run/secrets/{name}";
        try
        {
            return File.ReadAllText(path).Trim();
        }
        catch
        {
            Console.Error.WriteLine($"Could not read secret: {path}");
            Environment.Exit(1);
            throw; // unreachable
        }
    }
}
