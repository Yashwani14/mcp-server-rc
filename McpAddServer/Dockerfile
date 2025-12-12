# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file
COPY McpAddServer.csproj .

# Restore dependencies
RUN dotnet restore "McpAddServer.csproj"

# Copy source code
COPY . .

# Build application
RUN dotnet build "McpAddServer.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "McpAddServer.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app

# Copy published application
COPY --from=publish /app/publish .

# Keep STDIN open for stdio transport
ENV DOTNET_URLS=http://+:5000

# Run the application
ENTRYPOINT ["dotnet", "McpAddServer.dll"]
