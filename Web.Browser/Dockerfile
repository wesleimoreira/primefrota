FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8081

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

RUN groupadd --system --gid 1001 appgroup \
    && useradd --system --uid 1001 --gid appgroup --no-create-home appuser

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish
WORKDIR /src

COPY ["Web.Browser/Web.Browser.csproj", "Web.Browser/"]
COPY ["Web.Shared/Web.Shared.csproj", "Web.Shared/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]

RUN dotnet restore "Web.Browser/Web.Browser.csproj"

COPY . .

RUN dotnet publish Web.Browser/Web.Browser.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish/ .

RUN mkdir -p /app/logs \
    && chown -R appuser:appgroup /app/logs

USER appuser

ENV ASPNETCORE_URLS=http://+:8081

ENTRYPOINT ["dotnet", "Web.Browser.dll"]