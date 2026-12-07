# ---------------- dotnet build ------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-build

WORKDIR /src

COPY csharp/WebApp.csproj .
RUN dotnet restore

COPY csharp .

RUN dotnet publish -c Release -o /app/publish

# ----------------- runtime ------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=dotnet-build /app/publish .

ENTRYPOINT ["dotnet", "WebApp.dll"]