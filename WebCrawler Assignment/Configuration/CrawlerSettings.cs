namespace WebCrawler.Configuration;

public sealed class CrawlerSettings
{
    public int MaxPages { get; set; } = 250;
    public int MaxPagesCompanyCheck { get; set; } = 50;
    public int MaxRequestRetries { get; set; } = 10;
    public long MaxSitemapDecompressedBytes { get; set; } = 50 * 1024 * 1024;
    public long MaxRobotsBytes { get; set; } = 10 * 1024 * 1024;
    public int MaxSitemaps { get; set; } = 500;
    public int MaxSitemapLinks { get; set; } = 50000;
    public int MaxSitemapIndices { get; set; } = 50000;
    public int MaxSitemapTotalLinks { get; set; } = 250000;
    public int MaxSitemapDepth { get; set; } = 10;
    public TimeSpan PageLoadTimeOut { get; set; } = TimeSpan.FromSeconds(30);
    public TimeSpan SessionTimeOut { get; set; } = TimeSpan.FromMinutes(15);
    public bool BlockImages { get; set; } = true;

    public int MaxChromeSessions { get; set; } = 5;
    public int MaxFirefoxSessions { get; set; } = 15;
    public int MaxEdgeSessions { get; set; } = 5;

    public string HubUrl { get; set; } = "http://localhost:4444/wd/hub";
    public string ProxyUrl { get; set; } = "http://localhost:8080";

    //set the user agent to a custom value to identify the crawler
    public string UserAgent { get; set; } = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:159.0) Gecko/20100101 Firefox/159.0 CoppermineCrawler/1.0";
}
