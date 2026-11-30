using Serilog.Context;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Endpoints;

public static class SessionEndpoint
{
    private static void MapSessionOpenEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/open", (SessionOpenRequest request, SeleniumSessionService sessions) =>
        {
            var (uid, response) = sessions.OpenSessionRemote(request.BrowserType);

            return response switch
            {
                SessionResponse.SessionCreatedSuccessfully => Results.Ok(new SessionOpenResult(uid!.ToString(), true)),
                SessionResponse.SessionLimitReached => TypedResults.Problem(title: "Session Limit Reached", statusCode: StatusCodes.Status503ServiceUnavailable),
                SessionResponse.UnsupportedBrowserType => Results.BadRequest("Browsertype not supported"),
                _ => Results.InternalServerError($"Failed to open session: {response}"),
            };
        });
    }

    private static void MapSessionCloseEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/close", (SessionCloseRequest request, SeleniumSessionService sessions) =>
        {
            using (LogContext.PushProperty("SessionId", request.Uuid))
            {
                var closeResponse = sessions.CloseSession(request.Uuid);
                return closeResponse switch
                {
                    SessionResponse.SessionClosedSuccessfully => Results.Ok(new SessionCloseResult(true)),
                    SessionResponse.SessionNotFound => Results.NotFound("Session not found"),
                    SessionResponse.SessionRequestOngoing => Results.Conflict("This session is still processing a request."),
                    SessionResponse.GuidParseFailure => Results.BadRequest("The uuid was not valid"),
                    _ => Results.InternalServerError($"Failed to close session: {closeResponse}"),
                };
            }
        });
    }

    public static IEndpointRouteBuilder MapSessionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        MapSessionOpenEndpoint(endpoints);
        MapSessionCloseEndpoint(endpoints);
        return endpoints;
    }
}
