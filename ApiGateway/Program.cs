using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Message = "Product Catalog API Gateway is running."
    });
});

app.MapReverseProxy();

app.Run();
