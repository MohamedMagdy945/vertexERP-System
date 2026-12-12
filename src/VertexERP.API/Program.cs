using VertexERP.API.Endpoints;
using VertexERP.API.Infrastructure.Configuration;
using VertexERP.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiDocumentation();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseApiDocumentation();

app.UseHttpsRedirection();

app.MapGet("/api/ping", (string? simulate) =>
        FakeResponses.Simulate(simulate) ?? Results.Ok(new PingResponse("pong", DateTime.UtcNow)))
    .WithName("Ping")
    .WithTags("Health")
    .WithSummary("Test endpoint")
    .WithDescription("Returns pong and the current UTC time. Used to verify the API and docs work.")
    .WithThreeResponses<PingResponse>();

app.MapDemoDepartmentEndpoints();

app.Run();


public record PingResponse(string Message, DateTime ServerTimeUtc);
