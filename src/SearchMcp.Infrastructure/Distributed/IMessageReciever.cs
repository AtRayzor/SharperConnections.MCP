namespace SearchMcp.Infrastructure;

public interface IMessageReceiver
{
    void Start(CancellationToken stoppingToken = default);
}