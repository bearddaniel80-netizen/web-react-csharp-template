using WebApp.Infrastructure;

namespace WebApp.Routes;

public static class ResultExtensions
{
    /// <summary>Relays a FastAPI response (status + body) to the caller.</summary>
    public static IResult ToHttpResult(this FastApiResult result) =>
        Results.Json(result.Data, statusCode: result.Status);
}
