using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SearchMcp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSearXngServer();
builder.Services.AddWebContentServices();
builder.Services.AddMessageStore();
builder.Services.AddHttpClient();

builder
    .Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.Use(async (context, next) =>
    {
        try
        {
            await next(context);

            _ = "anchor";
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                return;
            }
            
            context.Response.StatusCode =
                exception is BadHttpRequestException
                    ? 400
                    : context.Response.StatusCode;
            context.Response.StatusCode = context.Response.StatusCode < 400
                ? 500
                : context.Response.StatusCode;
            var errorMessage = $"{exception.Message}\n{exception.StackTrace}";
            var problemDetails = new ProblemDetails
            {
                Status = context.Response.StatusCode,
                Detail = errorMessage,
            };

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
);


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapMcp("/mcp");

app.Run();
