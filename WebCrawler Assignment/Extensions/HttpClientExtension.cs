using System.Net;
using WebCrawler.Configuration;

namespace WebCrawler.Extensions;

public static class HttpClientExtension
{
    public static IServiceCollection AddCrawlerHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        var userAgent = configuration.GetSection("Crawler").Get<CrawlerSettings>()?.UserAgent ?? "CoppermineCrawler/1.0";
        services.AddHttpClient("Crawler", client => { client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent); });
        services.AddHttpClient("Sitemap", client => { client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent); })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression =
                DecompressionMethods.GZip |
                DecompressionMethods.Deflate |
                DecompressionMethods.Brotli
            });

        services.AddHttpClient("HealthCheck", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }
}
