using Serilog;
using Serilog.Context;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Endpoints;

public static class CompanyEndpoint
{
    public static IEndpointRouteBuilder MapCompanyEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/company", async (
            CompanyRequest request,
            ICompanyChecker companyChecker,
            SeleniumSessionService sessions,
            CancellationToken cancellationToken) =>
        {
            using (LogContext.PushProperty("SessionId", request.Uuid))
            {
                Log.Information("Company check end point.");
                if (!CrawlUrlPolicy.TryGetHttpUri(request.DomainName, out var domainUri) || domainUri is null)
                {
                    return Results.BadRequest($"DomainName must be a valid HTTP or HTTPS URL.");
                }

                var (session, response) = sessions.BeginRequest(request.Uuid);
                return await SessionResponseHandler.HandleSessionResponse(response, async () =>
                {
                    try
                    {
                        var result = await companyChecker.CheckCompanyAsync(domainUri, session!, cancellationToken);
                        return Results.Ok(result);
                    }
                    finally
                    {
                        sessions.CompleteRequest(request.Uuid, cancellationToken.IsCancellationRequested || session?.DriverInvalidated == true);
                    }
                }, $"Company request failed: {response}");
            }
        });

        return endpoints;
    }
}
