using VertexERP.API.Extenstions;
using VertexERP.API.Infrastructure.Configuration;
using VertexERP.Application;
using VertexERP.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiDocumentation();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseApiDocumentation();

app.UseHttpsRedirection();

app.MapEndpoints(typeof(Program).Assembly);

app.Run();
