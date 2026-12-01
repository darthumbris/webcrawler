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
    private static ChromeOptions ConfigureChrome(bool blockImages)
    {
        var options = new ChromeOptions();
        options.AddArguments("--headless=new", "--window-size=1920,1080", "--no-sandbox", "--disable-dev-shm-usage");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalChromeOption("useAutomationExtension", "False");
        if (blockImages)
        {
            options.AddUserProfilePreference("profile.managed_default_content_settings.images", 2);
        }
        return options;
    }

    private static EdgeOptions ConfigureEdge(bool blockImages)
    {
        var options = new EdgeOptions();
        options.AddArguments("--headless=new", "--window-size=1920,1080", "--no-sandbox", "--disable-dev-shm-usage");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalEdgeOption("useAutomationExtension", "False");
        if (blockImages)
        {
            options.AddUserProfilePreference("profile.managed_default_content_settings.images", 2);
        }
        return options;
    }

    private static FirefoxOptions ConfigureFirefox(bool blockImages)
    {
        FirefoxOptions options = new()
        {
            PageLoadStrategy = PageLoadStrategy.Normal
        };
        options.AddArguments("--headless", "--width=1920", "--height=1080", "--disable-dev-shm-usage");
        if (blockImages)
        {
            options.SetPreference("permissions.default.image", 2);
        }
        return options;
    }

    //Local
    public static IWebDriver CreateGridInstance(BrowserType browserType, bool blockImages)
    {
        IWebDriver driver = browserType switch
        {
            BrowserType.Chrome => new ChromeDriver(ConfigureChrome(blockImages)),
            BrowserType.Edge => new EdgeDriver(ConfigureEdge(blockImages)),
            BrowserType.Firefox => new FirefoxDriver(ConfigureFirefox(blockImages)),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}"),
        };
        return driver;
    }

    private static ICapabilities GetCapabilities(BrowserType browserType, bool blockImages)
    {
        return browserType switch
        {
            BrowserType.Chrome => ConfigureChrome(blockImages).ToCapabilities(),
            BrowserType.Edge => ConfigureEdge(blockImages).ToCapabilities(),
            BrowserType.Firefox => ConfigureFirefox(blockImages).ToCapabilities(),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}"),
        };
    }

    //Using the GridHub
    public static IWebDriver CreateGridInstance(BrowserType browserType, string gridUrl, bool blockImages)
    {
        IWebDriver driver = CreateWebDriver(gridUrl, GetCapabilities(browserType, blockImages));

        return driver;
    }

    private static RemoteWebDriver CreateWebDriver(string hubUrl, ICapabilities capabilities)
    {
        TimeSpan timeSpan = new(0, 3, 0);

        return new RemoteWebDriver(new Uri(hubUrl), capabilities, timeSpan);
    }
}
