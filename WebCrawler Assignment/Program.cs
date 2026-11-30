using WebCrawler.Configuration;
using WebCrawler.Endpoints;
using WebCrawler.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddCrawlerOptions(builder.Configuration)
    .AddCrawlerServices()
    .AddCrawlerHttpClients(builder.Configuration);
builder.Host.UseCrawlerSerilog();

var app = builder.Build();

app.MapCompanyEndpoint();
app.MapCrawlEndpoint();
app.MapSessionEndpoints();
app.MapHealthEndpoints();

app.Run();

//TODO gebruik luna voor commits te doen
//TODO make sure to disable image loading (might have to use proxy for that?)
///TODO maybe replace my own robots thingy for nuget library (same for sitemaps?)

//TODO Voor selenium grid kijk ook naar de Distributed Mode
//hier je een router, distributor en nodes die daarmee connecten die allemaal
//op verschillende machines draaien
//op die manier kan je veel meer parallel alles checken