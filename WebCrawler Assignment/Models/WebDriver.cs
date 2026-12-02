using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;

namespace WebCrawler.Models;

public enum BrowserType
{
    Chrome,
    Edge,
    Firefox
}

public class WebcrawlerDriver
{
    private static Proxy CreateBrowserProxy(string proxyUrl)
    {
        var proxyUri = new Uri(proxyUrl, UriKind.Absolute);
        var proxyAddress = proxyUri.GetComponents(UriComponents.HostAndPort, UriFormat.UriEscaped);

        return new Proxy
        {
            Kind = ProxyKind.Manual,
            HttpProxy = proxyAddress,
            SslProxy = proxyAddress
        };
    }

    private static ChromeOptions ConfigureChrome(bool blockImages, string proxyUrl)
    {
        var options = new ChromeOptions();
        options.AddArguments("--headless=new", "--window-size=1920,1080", "--no-sandbox", "--disable-dev-shm-usage");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalChromeOption("useAutomationExtension", "False");
        if (blockImages)
        {
            options.AddUserProfilePreference("profile.managed_default_content_settings.images", 2);
            options.Proxy = CreateBrowserProxy(proxyUrl);
        }
        return options;
    }

    private static EdgeOptions ConfigureEdge(bool blockImages, string proxyUrl)
    {
        var options = new EdgeOptions();
        options.AddArguments("--headless=new", "--window-size=1920,1080", "--no-sandbox", "--disable-dev-shm-usage");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalEdgeOption("useAutomationExtension", "False");
        if (blockImages)
        {
            options.AddUserProfilePreference("profile.managed_default_content_settings.images", 2);
            options.Proxy = CreateBrowserProxy(proxyUrl);
        }
        return options;
    }

    private static FirefoxOptions ConfigureFirefox(bool blockImages, string proxyUrl)
    {
        FirefoxOptions options = new()
        {
            PageLoadStrategy = PageLoadStrategy.Normal
        };
        options.AddArguments("--headless", "--width=1920", "--height=1080");
        options.SetPreference("security.enterprise_roots.enabled", true);
        if (blockImages)
        {
            options.SetPreference("permissions.default.image", 2);
            options.Proxy = CreateBrowserProxy(proxyUrl);
        }
        return options;
    }

    //Local
    public static IWebDriver CreateGridInstance(BrowserType browserType, bool blockImages, string proxyUrl)
    {
        IWebDriver driver = browserType switch
        {
            BrowserType.Chrome => new ChromeDriver(ConfigureChrome(blockImages, proxyUrl)),
            BrowserType.Edge => new EdgeDriver(ConfigureEdge(blockImages, proxyUrl)),
            BrowserType.Firefox => new FirefoxDriver(ConfigureFirefox(blockImages, proxyUrl)),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}"),
        };
        return driver;
    }

    private static ICapabilities GetCapabilities(BrowserType browserType, bool blockImages, string proxyUrl)
    {
        return browserType switch
        {
            BrowserType.Chrome => ConfigureChrome(blockImages, proxyUrl).ToCapabilities(),
            BrowserType.Edge => ConfigureEdge(blockImages, proxyUrl).ToCapabilities(),
            BrowserType.Firefox => ConfigureFirefox(blockImages, proxyUrl).ToCapabilities(),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}"),
        };
    }

    //Using the GridHub
    public static IWebDriver CreateGridInstance(BrowserType browserType, string gridUrl, bool blockImages, string proxyUrl)
    {
        IWebDriver driver = CreateWebDriver(gridUrl, GetCapabilities(browserType, blockImages, proxyUrl));

        return driver;
    }

    private static RemoteWebDriver CreateWebDriver(string hubUrl, ICapabilities capabilities)
    {
        TimeSpan timeSpan = new(0, 3, 0);

        return new RemoteWebDriver(new Uri(hubUrl), capabilities, timeSpan);
    }
}
