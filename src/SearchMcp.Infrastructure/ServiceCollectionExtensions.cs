using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using SearchMcp.Core;
using SearchMcp.Infrastructure.Storage;

namespace SearchMcp.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSearXngServer()
        {
            services.AddHostedService<SearchServerLifecycle>();
            services.AddSingleton<ISearchServer, SearXngSearchServer>();

            return services;
        }

        public IServiceCollection AddWebContentServices()
        {
            services.AddTransient<IContentNormalizer, ContentNormalizer>();
            services.AddTransient<IContentChunker, ContentChunker>();
            services.AddSingleton<IContentClient, ContentClient>();

            return services;
        }

        public IServiceCollection AddMessageStore()
        {
            services.AddHostedService<InitializeReceiversHostedService>();
            services.AddDistributedMemoryCache();
            services.AddSingleton<IStore, MemCacheStore>();
            services.AddSingleton(ChannelProviderFactory.Create);
            services.AddKeyedSingleton(
                ChannelKey.Storage,
                ChannelProviderFactory.GetReader<StoreRequest>
            );
            services.AddKeyedSingleton(
                ChannelKey.Storage,
                ChannelProviderFactory.GetWriter<StoreRequest>
            );
            services.AddSingleton<
                IMessageReceiver,
                StoreRequestReceiver
            >();
            services.AddSingleton<IStoreRequestWriter, StoreRequestWriter>();

            return services;
        }
    }
}