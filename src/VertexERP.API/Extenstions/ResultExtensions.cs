using VertexERP.Application.Common.Results;

namespace VertexERP.API.Extenstions;

public static class ResultExtensions
{
    /// <summary>Maps a Result to 200 OK on success, or a 400 validation problem on failure.</summary>
    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        var errors = result.Errors
            .GroupBy(e => e.PropertyName ?? string.Empty)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());

        return Results.ValidationProblem(errors);
    }
}
