# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS builder

WORKDIR /build

# Copy solution and project files
COPY Cnab.sln ./
COPY src/ ./src/
COPY tests/ ./tests/

# Restore and build
RUN dotnet restore
RUN dotnet build -c Release --no-restore

# Publish
RUN dotnet publish src/Cnab/Cnab.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0

WORKDIR /app

# Copy published application
COPY --from=builder /app/publish .

# Expose port
EXPOSE 80

# Run the application
ENTRYPOINT ["dotnet", "Cnab.dll"]
