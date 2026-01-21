# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/Activity/Activity.API/Activity.API.csproj", "Services/Activity/Activity.API/"]
COPY ["BuildingBlocks/BuildingBlocks/BuildingBlocks.csproj", "BuildingBlocks/BuildingBlocks/"]
COPY ["Services/Activity/Activity.Application/Activity.Application.csproj", "Services/Activity/Activity.Application/"]
COPY ["Services/Activity/Activity.Domain/Activity.Domain.csproj", "Services/Activity/Activity.Domain/"]
COPY ["Services/Activity/Activity.Infrastructure/Activity.Infrastructure.csproj", "Services/Activity/Activity.Infrastructure/"]
RUN dotnet restore "./Services/Activity/Activity.API/Activity.API.csproj"
COPY . .
WORKDIR "/src/Services/Activity/Activity.API"
RUN dotnet build "./Activity.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Activity.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Activity.API.dll"]