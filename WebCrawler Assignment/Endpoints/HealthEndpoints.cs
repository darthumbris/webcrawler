using Microsoft.Extensions.Options;
using Serilog;
using System.Text.Json;
using WebCrawler.Configuration;
using WebCrawler.Models;

namespace WebCrawler.Endpoints;

public static class HealthEndpoints
{
    private static bool HasActiveSession(JsonElement? session)
    {
        return session.HasValue &&
               session.Value.ValueKind is not JsonValueKind.Null and
               not JsonValueKind.Undefined;
    }

    private static string GetBrowserName(JsonElement stereotype)
    {
        if (stereotype.ValueKind == JsonValueKind.Object &&
            stereotype.TryGetProperty("browserName", out var browserName) &&
            browserName.ValueKind == JsonValueKind.String)
        {
            return browserName.GetString() ?? "unknown";
        }

        return "unknown";
    }

    private static void MapHealthLiveEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health/live", () =>
        {
            return Results.Ok(new
            {
                status = "healthy",
                service = "webcrawler",
                timestamp = DateTimeOffset.UtcNow,
            });
        });
    }

    private static void MapHealthGridEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health/grid", async (
            IHttpClientFactory httpClientFactory,
            IOptions<CrawlerSettings> options,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var hubUri = new Uri(options.Value.HubUrl);
                var statusUri = new UriBuilder(hubUri)
                {
                    Path = "/status",
                    Query = string.Empty,
                    Fragment = string.Empty
                }.Uri;

                var client = httpClientFactory.CreateClient("HealthCheck");

                using var response = await client.GetAsync(statusUri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    Log.Warning("Selenium Grid nodes check return HTTP status {StatusCode}", response.StatusCode);
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                var gridStatus = await response.Content.ReadFromJsonAsync<SeleniumGridStatusResponse>(cancellationToken);
                if (gridStatus?.Value is null)
                {
                    Log.Warning("Selenium Grid is not ready");
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                var nodes = gridStatus.Value.Nodes ?? [];
                var availableNodes = nodes.Count(n => string.Equals(n.Availability, "UP", StringComparison.OrdinalIgnoreCase));

                var slots = nodes.SelectMany(node => (node.Slots ?? []).Select(slot => new
                {
                    NodeId = node.Id,
                    Browser = GetBrowserName(slot.Stereotype),
                    IsActive = HasActiveSession(slot.Session)
                }));
                var activeSessionCount = slots.Count(slot => slot.IsActive);
                var browserSummary = slots.GroupBy(slot => slot.Browser)
                    .Select(group => new
                    {
                        browser = group.Key,
                        nodes = group
                    .Select(slot => slot.NodeId)
                    .Where(id => id is not null)
                    .Distinct()
                    .Count(),
                        totalSlots = group.Count(),
                        activeSessions = group.Count(slot => slot.IsActive),
                        availableSlots = group.Count(slot => !slot.IsActive)
                    })
                    .OrderBy(summary => summary.browser)
                    .ToArray();

                return Results.Ok(new
                {
                    ready = gridStatus.Value.Ready,
                    service = "webcrawler",
                    seleniumGrid = "available",
                    totalNodes = nodes.Count,
                    availableNodes,
                    activeSessions = activeSessionCount,
                    browsers = browserSummary,
                    timestamp = DateTimeOffset.UtcNow,
                });
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Log.Warning("Selenium Grid nodes check timed out.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (HttpRequestException ex)
            {
                Log.Warning(ex, "Selenium Grid nodes check failed.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (JsonException ex)
            {
                Log.Warning(ex, "Selenium Grid nodes returned an invalid status response.");

                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Unexpected error during Selenium Grid nodes check.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });
    }

    private static void MapHealthReadyEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health/ready", async (
            IHttpClientFactory httpClientFactory,
            IOptions<CrawlerSettings> options,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var hubUri = new Uri(options.Value.HubUrl);
                var statusUri = new UriBuilder(hubUri)
                {
                    Path = "/status",
                    Query = string.Empty,
                    Fragment = string.Empty
                }.Uri;

                var client = httpClientFactory.CreateClient("HealthCheck");

                using var response = await client.GetAsync(
                    statusUri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    Log.Warning("Selenium Grid readiness check return HTTP status {StatusCode}", response.StatusCode);
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                var gridStatus = await response.Content.ReadFromJsonAsync<SeleniumGridStatusResponse>(cancellationToken);

                if (gridStatus?.Value.Ready != true)
                {
                    Log.Warning("Selenium Grid is not ready");
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                return Results.Ok(new
                {
                    status = "ready",
                    service = "webcrawler",
                    seleniumGrid = "available",
                    timestamp = DateTimeOffset.UtcNow
                });
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Log.Warning("Selenium Grid readiness check timed out.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (HttpRequestException ex)
            {
                Log.Warning(ex, "Selenium Grid readiness check failed.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (JsonException ex)
            {
                Log.Warning(ex, "Selenium Grid returned an invalid status response.");

                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Unexpected error during Selenium Grid readiness check.");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });
    }

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        MapHealthLiveEndpoint(endpoints);
        MapHealthReadyEndpoint(endpoints);
        MapHealthGridEndpoint(endpoints);
        return endpoints;
    }
}
