using Microsoft.Extensions.DependencyInjection;
using SearchMcp.Core;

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
    }
    
}