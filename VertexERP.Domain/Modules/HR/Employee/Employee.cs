using VertexERP.Domain.Common;

namespace VertexERP.Domain.Modules.HR.Employee;

public class Employee
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string EmployeeNumber { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public Guid DepartmentId { get; set; }

    public string JobTitle { get; set; } = null!;

    public DateOnly HireDate { get; set; }

    public bool IsActive { get; set; }

    public Department Department { get; set; } = null!;

    private Employee() { }

    public static DomainResult<Employee> Create(
         string employeeNumber,
         string firstName,
         string lastName,
         DateOnly hireDate)
    {
        if (hireDate > DateOnly.FromDateTime(DateTime.UtcNow))
            return DomainResult<Employee>.Failure(
                "Hire date cannot be in the future.");

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeNumber = employeeNumber,
            FirstName = firstName,
            LastName = lastName,
            HireDate = hireDate,
            IsActive = true
        };

        return DomainResult<Employee>.Success(employee);
    }
}