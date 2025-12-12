using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure logs to stderr which helps some MCP clients parse logs
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Register MCP server using the SDK, using stdio transport and scanning this assembly for tools
// Register HttpClient for tools that need to call APIs
builder.Services.AddHttpClient();

// Register MCP server using the SDK, using stdio transport and scanning this assembly for tools
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
