using System.Text.Json;

namespace WebCrawler.Models;

public sealed record SeleniumGridStatusResponse(
    SeleniumGridStatusValue Value);

public sealed record SeleniumGridStatusValue(
    bool Ready, string? Message, IReadOnlyList<SeleniumGridNode>? Nodes);

public sealed record SeleniumGridNode(
    string? Id,
    string? Availability,
    int MaxSessions,
    IReadOnlyList<SeleniumGridSlot>? Slots);

public sealed class SeleniumGridSlot
{
    public JsonElement? Session { get; set; }
    public JsonElement Stereotype { get; set; }
}