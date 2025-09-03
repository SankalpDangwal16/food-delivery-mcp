# MCP Client Configuration Guide

This guide provides configuration examples for connecting to the Food Delivery MCP Server from various MCP clients.

## Prerequisites

- .NET 9.0 SDK installed
- Food Delivery MCP Server repository cloned
- Server built successfully (`dotnet build`)

## Claude Desktop Configuration

### Option 1: Using Built Binary (Recommended - Fastest)

**IMPORTANT: Build the project first:**
```bash
cd /path/to/food-delivery-mcp
dotnet build src/FoodDeliveryMcp.Server -c Release
```

Then add this to your Claude Desktop config file (`~/Library/Application Support/Claude/claude_desktop_config.json` on macOS):

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "/path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server/bin/Release/net9.0/FoodDeliveryMcp.Server"
    }
  }
}
```

**Note:** After any code changes, rebuild with `dotnet build -c Release` and restart Claude Desktop.

### Option 2: Development Mode (Auto-rebuild)

This option rebuilds automatically when code changes:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server",
        "-c",
        "Release"
      ]
    }
  }
}
```

### Option 3: Using Published Binary

For distribution, publish the application:
```bash
cd /path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server
dotnet publish -c Release -o ./publish
```

Then use this configuration:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "/path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server/publish/FoodDeliveryMcp.Server"
    }
  }
}
```

### Option 3: Using dotnet exec

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": [
        "exec",
        "/path/to/food-delivery-mcp/src/FoodDeliveryMcp.Server/bin/Release/net9.0/FoodDeliveryMcp.Server.dll"
      ]
    }
  }
}
```

## Windows Configuration

For Windows users, adjust the paths accordingly:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\path\\to\\food-delivery-mcp\\src\\FoodDeliveryMcp.Server",
        "--no-build"
      ]
    }
  }
}
```

Or using the executable:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "C:\\path\\to\\food-delivery-mcp\\src\\FoodDeliveryMcp.Server\\publish\\FoodDeliveryMcp.Server.exe"
    }
  }
}
```

## Linux Configuration

For Linux users:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/home/user/food-delivery-mcp/src/FoodDeliveryMcp.Server",
        "--no-build"
      ]
    }
  }
}
```

## Docker Configuration (Optional)

If you prefer using Docker, first create a Dockerfile:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish src/FoodDeliveryMcp.Server -c Release -o out

FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["./FoodDeliveryMcp.Server"]
```

Then use this configuration:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "docker",
      "args": [
        "run",
        "-i",
        "--rm",
        "food-delivery-mcp:latest"
      ]
    }
  }
}
```

## Verification Steps

1. **Build the server:**
   ```bash
   cd /path/to/food-delivery-mcp
   dotnet build src/FoodDeliveryMcp.Server
   ```

2. **Test the server manually:**
   ```bash
   echo '{"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"test","version":"1.0.0"}},"jsonrpc":"2.0","id":1}' | dotnet run --project src/FoodDeliveryMcp.Server --no-build
   ```

   You should see a JSON response with server capabilities.

3. **Add to Claude Desktop:**
   - Edit your Claude Desktop config file
   - Add the food-delivery server configuration
   - Restart Claude Desktop

4. **Verify in Claude:**
   - Open Claude Desktop
   - The MCP icon should show the food-delivery server as connected
   - Try commands like "Show me available restaurants" or "Search for Italian restaurants"

## Available Tools

Once connected, you'll have access to:
- 16 tools for restaurant, order, delivery, and pricing operations
- 5 data resources for analytics and insights
- 6 coding challenge prompts for assessments

## Troubleshooting

### Server not starting
- Ensure .NET 9.0 SDK is installed: `dotnet --version`
- Check the project builds: `dotnet build`
- Verify the path in your config is correct

### Server not responding
- Check logs: The server writes debug info to stderr
- Test manually with the echo command above
- Ensure no other process is interfering

### Permission issues (macOS/Linux)
- Make the published binary executable: `chmod +x FoodDeliveryMcp.Server`

### Windows-specific issues
- Use forward slashes or escaped backslashes in paths
- Run as administrator if needed

## Environment Variables (Optional)

You can add environment variables for configuration:

```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": ["run", "--project", "/path/to/server"],
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "LOGGING_LEVEL": "Debug"
      }
    }
  }
}
```

## Support

For issues or questions:
1. Check the [SETUP.md](SETUP.md) guide
2. Review the [CHALLENGES.md](CHALLENGES.md) for usage examples
3. Open an issue in the repository