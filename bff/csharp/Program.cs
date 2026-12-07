using Microsoft.AspNetCore.Http.Features;
using WebApp.Infrastructure;
using WebApp.Routes;
using WebApp.Services;

const long MaxUploadBytes = 100L * 1024 * 1024;

var builder = WebApplication.CreateBuilder(args);

// ---------- Hosting ----------
builder.WebHost.UseUrls("http://0.0.0.0:4000");
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = MaxUploadBytes);
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = MaxUploadBytes);

// ---------- Services ----------
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddProblemDetails();

builder.Services.AddFastApi();
builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddScoped<IUploadService, UploadService>();

var app = builder.Build();

// ---------- Pipeline ----------
app.UseExceptionHandler();
app.UseCors();

// ---------- Routes ----------
app.MapDataRoutes();
app.MapUploadRoutes();

app.Run();
