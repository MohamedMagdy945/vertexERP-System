using Mapster;
using Microsoft.EntityFrameworkCore;
using VertexERP.Application.Common.Abstractions.Endpoint;
using VertexERP.Application.Common.Abstractions.Persistence;
using VertexERP.Application.Shared.Results;
using VertexERP.Domain.Modules.HR.Employee;

namespace VertexERP.Application.Modules.HR.Employees;

public sealed class Handler(IAppDbContext dbContext) : IHandler
{
    public async Task<Result<Response>> HandleAsync(Request request, CancellationToken ct)
    {
        var user = await dbContext.Users
        .FirstOrDefaultAsync(x => x.Id == request.UserId, ct);

        if (user is null)
            return Result<Response>.Failure("User was not found.");

        var employeeResult = Employee.Create(
            request.EmployeeNumber,
            request.FirstName,
            request.LastName,
            request.HireDate);

        if (employeeResult.IsFailure)
            return Result<Response>.Failure(employeeResult.Error!);

        var employee = employeeResult.Value!;

        dbContext.Employees.Add(employee);

        await dbContext.SaveChangesAsync(ct);

        var response = employee.Adapt<Response>();

        return Result<Response>.Success(response);
    }
}