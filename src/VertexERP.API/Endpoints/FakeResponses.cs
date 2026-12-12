namespace VertexERP.API.Endpoints;

/// <summary>
/// Fake responses for testing the API docs (Scalar). Pass <c>?simulate=invalid</c> or
/// <c>?simulate=error</c> to any demo endpoint to get the 400 / 500 response.
/// </summary>
public static class FakeResponses
{
    public const string Invalid = "invalid";
    public const string Error = "error";

    /// <summary>Returns a fake 400/500 when requested, otherwise null so the endpoint continues normally.</summary>
    public static IResult? Simulate(string? simulate) => simulate?.ToLowerInvariant() switch
    {
        Invalid => Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not valid",
            detail: "Fake validation error returned for testing."),
        Error => Results.Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Server error",
            detail: "Fake server error returned for testing."),
        _ => null
    };

    /// <summary>Documents the 3 responses (200, 400, 500) on an endpoint.</summary>
    public static RouteHandlerBuilder WithThreeResponses<TOk>(this RouteHandlerBuilder builder,
        int okStatus = StatusCodes.Status200OK) =>
        builder.Produces<TOk>(okStatus)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
}
