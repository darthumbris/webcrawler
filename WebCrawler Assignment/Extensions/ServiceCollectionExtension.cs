using WebCrawler.Services;

namespace WebCrawler.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddCrawlerServices(this IServiceCollection services)
    {
        services.AddSingleton<SeleniumSessionService>();
        services.AddHostedService<SessionCleanupService>();
        services.AddScoped<ICrawlService, CrawlService>();
        services.AddScoped<ICompanyChecker, CompanyChecker>();

        return services;
    }
}
