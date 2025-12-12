# MCP Add Server

This project implements a minimal Model Context Protocol (MCP) server in C# using the MCP SDK. It exposes a single tool `add` that returns the sum of two numbers. The server uses `stdio` as its default transport so it can be used by any MCP client that supports stdio (including VS Code MCP clients).

Quick start (local):

1. Build:

```pwsh
cd McpAddServer
dotnet build
```

2. Run:

```pwsh
dotnet run
```

3. Example request (send to the server's stdin):

```json
{"name":"Add","arguments":{"a":5,"b":3}}
```

Expected response (JSON on stdout):

```json
3
```

Docker:

```pwsh
cd McpAddServer
docker build -t mcp-add-server:latest .
docker run -it --rm mcp-add-server:latest
```

Notes:
- The project uses `ModelContextProtocol` (prerelease) NuGet package and `Microsoft.Extensions.Hosting` for hosting.
- The server registers tools from the running assembly via `WithToolsFromAssembly()`.
