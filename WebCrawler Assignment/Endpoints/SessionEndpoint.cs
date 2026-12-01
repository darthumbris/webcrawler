using Serilog.Context;
using WebCrawler.Models;
using WebCrawler.Services;

namespace WebCrawler.Endpoints;

public static class SessionResponseHandler
{
    public static async Task<IResult> HandleSessionResponse(SessionResponse response, Func<Task<IResult>> resultFunction, string failMessage)
    {
        return response switch
        {
            SessionResponse.SessionCreatedSuccessfully => await resultFunction(),
            SessionResponse.SessionLimitReached => TypedResults.Problem(title: "Session Limit Reached", statusCode: StatusCodes.Status503ServiceUnavailable),
            SessionResponse.UnsupportedBrowserType => Results.BadRequest("Browsertype not supported"),
            SessionResponse.SessionClosedSuccessfully => await resultFunction(),
            SessionResponse.SessionNotFound => Results.NotFound("Session not found"),
            SessionResponse.SessionRequestOngoing => Results.Conflict("This session is still processing a request."),
            SessionResponse.GuidParseFailure => Results.BadRequest("The uuid was not valid"),
            SessionResponse.SessionCreationFailure => Results.InternalServerError(failMessage),
            SessionResponse.SessionCloseFailure => Results.InternalServerError(failMessage),
            SessionResponse.SessionFound => await resultFunction(),
            _ => Results.InternalServerError(failMessage),
        };
    }
}

public static class SessionEndpoint
{
    private static void MapSessionOpenEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/open", (SessionOpenRequest request, SeleniumSessionService sessions) =>
        {
            var (uid, response) = sessions.OpenSessionRemote(request.BrowserType);

            return SessionResponseHandler.HandleSessionResponse(response,
                async () => Results.Ok(new SessionOpenResult(uid!.ToString() ?? string.Empty)),
                $"Failed to open session: {response}");
        });
    }

    private static void MapSessionCloseEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/close", (SessionCloseRequest request, SeleniumSessionService sessions) =>
        {
            using (LogContext.PushProperty("SessionId", request.Uuid))
            {
                var closeResponse = sessions.CloseSession(request.Uuid);
                return SessionResponseHandler.HandleSessionResponse(closeResponse,
                    async () => Results.Ok(new SessionCloseResult(true)),
                    $"Failed to close session: {closeResponse}");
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
