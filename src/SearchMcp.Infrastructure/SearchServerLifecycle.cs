using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SearchMcp.Infrastructure;

public sealed class SearchServerLifecycle(ILogger<SearchServerLifecycle> logger): IHostedService
{
    private const string ContainerName = "searxng-search-server";
    private const string ImageName = "searxng/searxng:latest";
    private const int Port = 5005; // Change if needed

    public async Task StartAsync(CancellationToken ct)
    {
        // Check if container is already running
        if (await IsContainerRunning())
            return;

        // Pull the latest image
        await RunDockerCommand($"pull {ImageName}");

        // Start the container
        string runArgs = $"run -d --rm --name {ContainerName} -p {Port}:8888 {ImageName}";
        await RunDockerCommand(runArgs);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await StopContainer();
    }

    private  async Task StopContainer()
    {
        if (! await IsContainerRunning())
        {
            return;
        }
        
        try
        {
            await RunDockerCommand($"stop {ContainerName}");
        }
        catch (Exception e)
        {
            logger.LogError("{}", e.Message);
        }
    }

    private static async Task<bool> IsContainerRunning()
    {
        var result = await RunDockerCommand(
            $"ps --filter name={ContainerName} --filter status=running --format" 
            + " {{.Names}}"
        );
        return result.Trim() == ContainerName;
    }

    private static async Task<string> RunDockerCommand(string args)
    {
        var processStartInfo = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(processStartInfo);

        if (process is null)
        {
            throw new InvalidOperationException();
        }

        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        return process.ExitCode is not 0
            ? throw new InvalidOperationException(
                $"Docker command failed: {args}\n{error}"
            )
            : output;
    }
}