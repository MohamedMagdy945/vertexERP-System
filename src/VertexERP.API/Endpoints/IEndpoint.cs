namespace VertexERP.API.Endpoints;

/// <summary>An endpoint (or group of endpoints) that registers its own routes. Discovered automatically.</summary>
public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
