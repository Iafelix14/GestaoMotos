# Use the official .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution file
COPY *.sln .

# Copy project files
COPY GestaoMotos.Api/*.csproj ./GestaoMotos.Api/
COPY GestaoMotos.Application/*.csproj ./GestaoMotos.Application/
COPY GestaoMotos.Domain/*.csproj ./GestaoMotos.Domain/
COPY GestaoMotos.Infrastructure/*.csproj ./GestaoMotos.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy all source code
COPY . .

# Build the application
WORKDIR /src/GestaoMotos.Api
RUN dotnet build -c Release -o /app/build

# Publish the application
RUN dotnet publish -c Release -o /app/publish

# Use the official .NET 8 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create uploads directory
RUN mkdir -p /app/uploads

# Copy published application
COPY --from=build /app/publish .

# Expose port
EXPOSE 8080

# Set entry point
ENTRYPOINT ["dotnet", "GestaoMotos.Api.dll"]

