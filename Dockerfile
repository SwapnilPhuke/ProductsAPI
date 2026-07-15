# ── Build Stage ────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/API/ProductsAPI.API.csproj", "src/API/"]
COPY ["src/Application/ProductsAPI.Application.csproj", "src/Application/"]
COPY ["src/Domain/ProductsAPI.Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/ProductsAPI.Infrastructure.csproj", "src/Infrastructure/"]

RUN dotnet restore "src/API/ProductsAPI.API.csproj"

COPY . .

WORKDIR "/src/src/API"
RUN dotnet build "ProductsAPI.API.csproj" -c Release -o /app/build --no-restore

# ── Publish Stage ──────────────────────────────────────────────────────────────
FROM build AS publish
RUN dotnet publish "ProductsAPI.API.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

# ── Runtime Stage ──────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN groupadd -r appgroup && useradd -r -g appgroup appuser
USER appuser

EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductsAPI.API.dll"]
