using System.ComponentModel.DataAnnotations;

namespace Employee.Application.Employees;

/// <summary>Details required to create an employee.</summary>
public sealed record CreateEmployeeRequest
{
    [Required, StringLength(100)]
    public required string FirstName { get; init; }

    [Required, StringLength(100)]
    public required string LastName { get; init; }

    [Required, EmailAddress, StringLength(320)]
    public required string Email { get; init; }

    [Required, StringLength(100)]
    public required string Department { get; init; }

    [Required]
    public required DateTimeOffset HireDate { get; init; }
}
