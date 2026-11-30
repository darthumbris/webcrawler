using Serilog;
using Serilog.Templates;
using Serilog.Templates.Themes;

namespace WebCrawler.Extensions;

public static class SerilogExtension
{
    public static IHostBuilder UseCrawlerSerilog(this IHostBuilder host)
    {
        Log.Logger = new LoggerConfiguration()
        .Enrich.FromLogContext()
        .WriteTo.Console(
        new ExpressionTemplate(
            "[{@t:HH:mm:ss} {@l:u3}] " +
            "{#if SessionId is not null}[{SessionId}] {#end}" +
            "{@m}\n{@x}", theme: TemplateTheme.Literate)
        )
        .CreateLogger();

        host.UseSerilog();

        return host;
    }
}
