using Serilog;
using Serilog.Context;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Endpoints;

public static class CrawlEndpoint
{
    public static IEndpointRouteBuilder MapCrawlEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/crawl", async (
            CrawlRequest request,
            ICrawlService crawler,
            SeleniumSessionService sessions,
            CancellationToken cancellationToken) =>
        {
            using (LogContext.PushProperty("SessionId", request.Uuid))
            {
                Log.Information("Crawl endpoint trying domain: {Url}", request.DomainName);
                if (!CrawlUrlPolicy.TryGetHttpUri(request.DomainName, out var domainUri) || domainUri is null)
                {
                    return Results.BadRequest($"DomainName must be a valid HTTP or HTTPS URL.");
                }

                var (session, response) = sessions.BeginRequest(request.Uuid);

                switch (response)
                {
                    case SessionResponse.SessionFound:
                        break;
                    case SessionResponse.SessionNotFound:
                        return Results.NotFound("Session not found");
                    case SessionResponse.GuidParseFailure:
                        return Results.BadRequest("The uuid is not valid.");
                    case SessionResponse.SessionRequestOngoing:
                        return Results.Conflict("This session is already processing a request.");
                    default:
                        return Results.InternalServerError($"Crawl request failed: {response}");
                }

                try
                {
                    var result = await crawler.CrawlAsync(
                        domainUri,
                        request.CompanyCheck,
                        request.UseSitemaps ?? false,
                        session!,
                        cancellationToken);

                    return Results.Ok(result);
                }
                finally
                {
                    sessions.CompleteRequest(request.Uuid, cancellationToken.IsCancellationRequested || session?.DriverInvalidated == true);
                }
            }
        });
        return endpoints;
    }
}
