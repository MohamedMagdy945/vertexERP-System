using System.Reflection;
using VertexERP.API.Endpoints;

namespace VertexERP.API.Extenstions;

public static class EndpointExtensions
{
    /// <summary>Creates and maps every non-abstract IEndpoint implementation found in the assembly under /api.</summary>
    public static IEndpointRouteBuilder MapEndpoints(
        this IEndpointRouteBuilder app,
        Assembly assembly)
    {
        var apiGroup = app.MapGroup("/api");

        var endpointTypes = assembly
            .DefinedTypes
            .Where(type =>
                type is { IsAbstract: false, IsInterface: false } &&
                typeof(IEndpoint).IsAssignableFrom(type));

        foreach (var endpointType in endpointTypes)
        {
            if (Activator.CreateInstance(endpointType.AsType()) is IEndpoint endpoint)
            {
                endpoint.MapEndpoint(apiGroup);
            }
        }

        return app;
    }
}
