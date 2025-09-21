# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated9.0 AS base
WORKDIR /home/site/wwwroot
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Simaira-MCP-LangChain-Agent/Simaira-MCP-LangChain-Agent.csproj", "Simaira-MCP-LangChain-Agent/"]


RUN dotnet restore "./Simaira-MCP-LangChain-Agent/Simaira-MCP-LangChain-Agent.csproj"

COPY . .

WORKDIR "/src/Simaira-MCP-LangChain-Agent"
RUN dotnet build "./Simaira-MCP-LangChain-Agent.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Simaira-MCP-LangChain-Agent.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /home/site/wwwroot

COPY --from=publish /app/publish .

# Copy local.settings.json explicitly (for local/dev containers)
# NOTE: Do not use this in production images containing secrets
COPY Simaira-MCP-LangChain-Agent/local.settings.json ./local.settings.json

ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true