FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/UrlShortener.TokenRangeService/UrlShortener.TokenRangeService.csproj", "src/UrlShortener.TokenRangeService/"]
RUN dotnet restore "src/UrlShortener.TokenRangeService/UrlShortener.TokenRangeService.csproj"
COPY . .
WORKDIR "/src/src/UrlShortener.TokenRangeService"
RUN dotnet build "UrlShortener.TokenRangeService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "UrlShortener.TokenRangeService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UrlShortener.TokenRangeService.dll", "--urls", "http://0.0.0.0:8080"]
