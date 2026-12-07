using WebApp.Services;

namespace WebApp.Routes;

public static class DataRoutes
{
    public static IEndpointRouteBuilder MapDataRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");

        group.MapGet("/data", async (IDataService data, CancellationToken ct) =>
            (await data.GetDataAsync(ct)).ToHttpResult());

        return app;
    }
}
