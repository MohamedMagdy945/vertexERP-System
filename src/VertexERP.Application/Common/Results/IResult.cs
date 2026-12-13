namespace VertexERP.Application.Common.Results;

public interface IResult<TSelf>
    where TSelf : IResult<TSelf>
{
    static abstract TSelf Failure(
        IReadOnlyCollection<Error> errors);
}