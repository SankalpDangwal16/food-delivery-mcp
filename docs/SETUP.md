# Setup Instructions

## Prerequisites

- .NET 8.0 SDK or later
- Claude Desktop app (or another MCP-compatible client)
- Git
- Visual Studio 2022, VS Code, or Rider (optional but recommended)

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/your-org/food-delivery-mcp.git
cd food-delivery-mcp
```

### 2. Build the Project

```bash
cd src
dotnet build
```

### 3. Run Tests (Optional)

```bash
dotnet test
```

### 4. Configure Claude Desktop

Add the following to your Claude Desktop configuration file:

**On macOS**: `~/Library/Application Support/Claude/claude_desktop_config.json`
**On Windows**: `%APPDATA%\Claude\claude_desktop_config.json`

### Option 1: Using Full Path to dotnet (Recommended)
```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "/usr/local/share/dotnet/dotnet",
      "args": ["run", "--project", "/Users/prabathudakandage/Repos/propel-ventures/food-delivery-mcp/src/FoodDeliveryMcp.Server/FoodDeliveryMcp.Server.csproj"],
      "env": {}
    }
  }
}
```

### Option 2: Using dotnet with PATH environment
```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "dotnet",
      "args": ["run", "--project", "/Users/prabathudakandage/Repos/propel-ventures/food-delivery-mcp/src/FoodDeliveryMcp.Server/FoodDeliveryMcp.Server.csproj"],
      "env": {
        "PATH": "/usr/local/share/dotnet:/usr/local/bin:/opt/homebrew/bin:/usr/bin:/bin:/usr/sbin:/sbin"
      }
    }
  }
}
```

### Option 3: Using Pre-built Executable (Alternative)
First build the standalone executable:
```bash
cd /Users/prabathudakandage/Repos/propel-ventures/food-delivery-mcp/src/FoodDeliveryMcp.Server
dotnet publish -c Release --self-contained -r osx-arm64 -o ./publish
```

Then configure Claude Desktop:
```json
{
  "mcpServers": {
    "food-delivery": {
      "command": "/Users/prabathudakandage/Repos/propel-ventures/food-delivery-mcp/src/FoodDeliveryMcp.Server/publish/FoodDeliveryMcp.Server",
      "args": [],
      "env": {}
    }
  }
}
```

**Note**: Replace the paths above with your actual repository location.

### 5. Restart Claude Desktop

After updating the configuration, restart Claude Desktop to load the MCP server.

## Verification

Once configured, you can verify the server is working by:

1. Opening Claude Desktop
2. Starting a new conversation
3. Asking Claude to list available MCP tools:
   ```
   What MCP tools are available for the food delivery system?
   ```

## Development Setup

### Running the Server Standalone

```bash
cd src/FoodDeliveryMcp.Server
dotnet run
```

The server will start and wait for MCP client connections via stdio.

### Debugging

1. Open the solution in your IDE
2. Set `FoodDeliveryMcp.Server` as the startup project
3. Add breakpoints as needed
4. Run in debug mode

### Adding New Features

1. **New Tools**: Add methods with `[McpServerTool]` attribute in the `Tools` folder
2. **New Resources**: Add methods with `[McpServerResource]` attribute in the `Resources` folder
3. **New Prompts**: Add methods with `[McpServerPrompt]` attribute in the `Prompts` folder
4. **New Services**: Add service classes in the `Services` folder and register in `Program.cs`

## Troubleshooting

### Server Not Starting

- Ensure .NET 8.0 SDK is installed: `dotnet --version`
- Check the path in Claude Desktop config is correct
- Look for error messages in Claude Desktop logs

### Tools Not Available

- Verify the server is running: Check Task Manager/Activity Monitor
- Ensure attributes are correctly applied to tool methods
- Rebuild the project after making changes

### Connection Issues

- Make sure no other process is using the same stdio streams
- Check firewall settings if using network transport
- Verify MCP SDK version compatibility

## Support

For issues or questions:
- Check the [CHALLENGES.md](CHALLENGES.md) for assessment details
- Review the example implementations in the codebase
- Contact your assessment coordinator