using System.Threading.Channels;
using AwesomeAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SearchMcp.Core;
using SearchMcp.Infrastructure;
using SearchMcp.Infrastructure.Storage;

namespace SearchMcp.Endpoints.IntegrationTests;

public class ServiceCollectionExtensionsIntegrationTests
{
    [Fact]
    public void AddSearXngServer_RegistersExpectedServices()
    {
        var services = new ServiceCollection();
        services.AddHttpClient();
        services.AddLogging(); // Required by SearXngSearchServer

        services.AddSearXngServer();
        var provider = services.BuildServiceProvider();

        provider.GetService<ISearchServer>().Should().BeOfType<SearXngSearchServer>();
        provider
            .GetServices<IHostedService>()
            .Should()
            .ContainSingle(x => x is SearchServerLifecycle);
    }

    [Fact]
    public void AddWebContentServices_RegistersExpectedServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<HttpClient>(); // Required by ContentClient

        services.AddWebContentServices();
        var provider = services.BuildServiceProvider();

        provider.GetService<IContentNormalizer>().Should().BeOfType<ContentNormalizer>();
        provider.GetService<IContentChunker>().Should().BeOfType<ContentChunker>();
        provider.GetService<IContentClient>().Should().BeOfType<ContentClient>();
    }

    [Fact]
    public void AddMessageStore_RegistersExpectedServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<HttpClient>(); // For ContentClient if needed by receivers
        services.AddSingleton<IStore, MemCacheStore>(); // For StoreRequestReceiver
        services.AddDistributedMemoryCache();
        services.AddMessageStore();
        var provider = services.BuildServiceProvider();

        provider
            .GetKeyedService<ChannelReader<StoreRequest>>(ChannelKey.Storage)
            .Should()
            .NotBeNull();
        provider
            .GetKeyedService<ChannelWriter<StoreRequest>>(ChannelKey.Storage)
            .Should()
            .NotBeNull();
        provider.GetService<ChannelProvider>().Should().NotBeNull();
        provider
            .GetService<IMessageReceiver>()
            .Should()
            .NotBeNull();
        provider.GetService<IStore>().Should().BeOfType<MemCacheStore>();
        provider
            .GetService<IStoreRequestWriter>()
            .Should()
            .BeOfType<StoreRequestWriter>();
        provider
            .GetServices<IHostedService>()
            .Should()
            .ContainSingle(x => x.GetType() == typeof(InitializeReceiversHostedService));
    }
}