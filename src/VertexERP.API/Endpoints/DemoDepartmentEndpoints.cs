namespace VertexERP.API.Endpoints;

public record DepartmentDto(int Id, string Name);

public record CreateDepartmentRequest(string Name);

/// <summary>Temporary in-memory endpoints used only to test the API docs.</summary>
public static class DemoDepartmentEndpoints
{
    private static readonly List<DepartmentDto> Departments =
    [
        new(1, "Finance"),
        new(2, "Human Resources")
    ];

    public static IEndpointRouteBuilder MapDemoDepartmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/demo/departments").WithTags("Demo Departments");

        group.MapGet("/", (string? simulate) => FakeResponses.Simulate(simulate) ?? Results.Ok(Departments))
            .WithName("GetDepartments")
            .WithSummary("List all departments")
            .WithThreeResponses<List<DepartmentDto>>();

        group.MapGet("/{id:int}", (int id, string? simulate) =>
                FakeResponses.Simulate(simulate) ??
                (Departments.FirstOrDefault(d => d.Id == id) is { } department
                    ? Results.Ok(department)
                    : Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not valid",
                        detail: "Department id is not valid.")))
            .WithName("GetDepartmentById")
            .WithSummary("Get a department by id")
            .WithThreeResponses<DepartmentDto>();

        group.MapPost("/", (CreateDepartmentRequest request, string? simulate) =>
            {
                if (FakeResponses.Simulate(simulate) is { } fake)
                    return fake;

                if (string.IsNullOrWhiteSpace(request.Name))
                    return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Name is required");

                var department = new DepartmentDto(Departments.Max(d => d.Id) + 1, request.Name.Trim());
                Departments.Add(department);
                return Results.Created($"/api/demo/departments/{department.Id}", department);
            })
            .WithName("CreateDepartment")
            .WithSummary("Create a department")
            .WithThreeResponses<DepartmentDto>(StatusCodes.Status201Created);

        return app;
    }
}
