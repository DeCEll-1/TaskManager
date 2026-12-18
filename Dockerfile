# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# we cd into src as to not cause conflicts that can happen in the root path, as by default docker uses root as the work dir
WORKDIR /src

# Copy project files and restore dependencies
COPY TaskManager.API/TaskManager.API.csproj TaskManager.API/
COPY TaskManager.Application/TaskManager.Application.csproj TaskManager.Application/
COPY TaskManager.Domain/TaskManager.Domain.csproj TaskManager.Domain/
COPY TaskManager.Infrastructure/TaskManager.Infrastructure.csproj TaskManager.Infrastructure/

RUN dotnet restore TaskManager.API/TaskManager.API.csproj

# Copy the rest of the source code and publish
COPY . .
WORKDIR /src/TaskManager.API
RUN dotnet publish TaskManager.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Default ASP.NET Core 8+ container port is 8080
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]