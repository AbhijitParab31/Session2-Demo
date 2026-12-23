// About this file: start-up of the MCP server. VS Code starts it when you click Start in
// .vscode/mcp.json and talks to it over stdin/stdout, so all logging goes to stderr.
// WithToolsFromAssembly publishes every [McpServerTool] method in this project.
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using LeaveManager.Core;
using LeaveManager.Mcp;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services.AddSingleton<PolicyStore>();
builder.Services.AddSingleton<JsonLeaveStore>();
builder.Services.AddSingleton<LeaveService>();
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
