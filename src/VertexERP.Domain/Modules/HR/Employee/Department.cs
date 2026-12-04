namespace VertexERP.Domain.Modules.HR.Employee;

public class Department
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public bool IsActive { get; set; }

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}