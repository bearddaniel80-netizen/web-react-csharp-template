using WebApp.Routers;
using WebApp.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://frontend:8080")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()));

var app = builder.Build();

app.UseCors();

app.MapMinioEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/data", () => Results.Ok(new { message = "Hello from ASP.NET Core" }))
   .AddEndpointFilter(ApiKeyCheck.VerifyInternalKey);

app.Run();