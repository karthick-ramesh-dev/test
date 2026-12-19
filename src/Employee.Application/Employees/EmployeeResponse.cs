namespace Employee.Application.Employees;

/// <summary>Employee details returned by the API.</summary>
public sealed record EmployeeResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Department,
    DateTimeOffset HireDate);
