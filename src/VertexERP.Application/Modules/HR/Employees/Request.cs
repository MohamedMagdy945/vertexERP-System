namespace VertexERP.Application.Modules.HR.Employees;

public sealed record Request(
    Guid UserId,
    string EmployeeNumber,
    string FirstName,
    string LastName,
    Guid DepartmentId,
    string JobTitle,
    DateOnly HireDate);