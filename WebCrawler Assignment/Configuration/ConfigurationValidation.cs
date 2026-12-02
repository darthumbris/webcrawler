namespace WebCrawler.Configuration;

public static class ConfigurationValidation
{
    public static IServiceCollection AddCrawlerOptions(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
        .AddOptions<CrawlerSettings>()
        .Bind(configuration.GetSection("Crawler"))
        .Validate(settings => settings.MaxPages > 0, "MaxPages must be greater than zero.")
        .Validate(settings => settings.MaxPagesCompanyCheck > 0, "MaxPagesCompanyCheck must be greater than zero.")
        .Validate(settings => settings.MaxRequestRetries >= 0, "MaxRequestRetries cannot be negative.")
        .Validate(settings => settings.MaxSitemapDecompressedBytes > 0, "MaxSitemapDecompressedBytes must be greater than zero.")
        .Validate(settings => settings.MaxRobotsBytes > 0, "MaxRobotsBytes must be greater than zero.")
        .Validate(settings => settings.MaxChromeSessions > 0, "MaxChromeSessions must be greater than zero.")
        .Validate(settings => settings.MaxFirefoxSessions > 0, "MaxFirefoxSessions must be greater than zero.")
        .Validate(settings => settings.MaxEdgeSessions > 0, "MaxEdgeSessions must be greater than zero.")
        .Validate(settings => settings.MaxSitemaps > 0, "MaxSitemaps must be greater than zero.")
        .Validate(settings => settings.MaxSitemapLinks > 0, "MaxSitemapLinks must be greater than zero.")
        .Validate(settings => settings.MaxSitemapIndices > 0, "MaxSitemapIndices must be greater than zero.")
        .Validate(settings => settings.MaxSitemapTotalLinks > 0, "MaxSitemapTotalLinks must be greater than zero.")
        .Validate(settings => settings.MaxSitemapDepth >= 0, "MaxSitemapDepth cannot be negative.")
        .Validate(settings => settings.PageLoadTimeOut > TimeSpan.Zero, "PageLoadTimeOut must be greater than zero.")
        .Validate(settings => settings.SessionTimeOut > TimeSpan.Zero, "SessionTimeOut must be greater than zero.")
        .Validate(settings => Uri.TryCreate(settings.HubUrl, UriKind.Absolute, out var hubUri) &&
            (hubUri.Scheme == Uri.UriSchemeHttp || hubUri.Scheme == Uri.UriSchemeHttps), "HubUrl must be a valid HTTP or HTTPS Url.")
        .Validate(settings => Uri.TryCreate(settings.ProxyUrl, UriKind.Absolute, out var proxyUri) &&
            (proxyUri.Scheme == Uri.UriSchemeHttp || proxyUri.Scheme == Uri.UriSchemeHttps), "ProxyUrl must be a valid HTTP or HTTPS Url.")
        .Validate(settings => !string.IsNullOrEmpty(settings.UserAgent), "UserAgent can't be empty.")
        .ValidateOnStart();

        services.AddOptions<RequestOptions>()
        .Bind(configuration.GetSection("Requests"))
        .Validate(settings => settings.RequestDelay >= TimeSpan.Zero, "Delay cannot be negative.")
        .Validate(settings => settings.RequestDelayOffset >= TimeSpan.Zero, "DelayOffset cannot be negative.")
        .Validate(settings => settings.ScrollDelay >= TimeSpan.Zero, "ScrollDelay cannot be negative.")
        .Validate(settings => settings.RequestTimeOut > TimeSpan.Zero, "RequestTimeout must be greater than zero.")
        .Validate(settings => settings.MaxScrolls > 0, "MaxScrolls must be greater than zero.")
        .ValidateOnStart();
        return services;
    }
}
