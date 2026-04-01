# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy the solution and project files first to restore dependencies
COPY *.sln .
COPY BugTracker.Api/*.csproj ./BugTracker.Api/
COPY BugTracker.Application/*.csproj ./BugTracker.Application/
COPY BugTracker.Infrastructure/*.csproj ./BugTracker.Infrastructure/
COPY BugTracker.Core/*.csproj ./BugTracker.Core/

# Restore dependencies
RUN dotnet restore

# Copy the remaining files and build the app
COPY . .
WORKDIR /app/BugTracker.Api
RUN dotnet publish -c Release -o /app/out

# Use the official .NET runtime image to run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Expose the port the app runs on
EXPOSE 8080
ENTRYPOINT ["dotnet", "BugTracker.Api.dll"]
