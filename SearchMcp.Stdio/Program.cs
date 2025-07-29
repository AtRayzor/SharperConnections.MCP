using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SearchMcp.Core;
using SearchMcp.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services.AddSearXngServer();
builder.Services.AddWebContentServices();

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder
    .Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<SearchTools>()
    .WithTools<SiteContent>();

await builder.Build().RunAsync();