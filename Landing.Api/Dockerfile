FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Landing.Api/Landing.Api.csproj", "Landing.Api/"]
COPY ["Landing.Application/Landing.Application.csproj", "Landing.Application/"]
COPY ["Landing.Domain/Landing.Domain.csproj", "Landing.Domain/"]
COPY ["Landing.Infrastructure/Landing.Infrastructure.csproj", "Landing.Infrastructure/"]
RUN dotnet restore "Landing.Api/Landing.Api.csproj"
COPY . .
WORKDIR "/src/Landing.Api"
RUN dotnet build "Landing.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Landing.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Landing.Api.dll"]
