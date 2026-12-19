namespace Employee.Domain.Entities;

public sealed class Employee
{
    private Employee()
    {
    }

    public Employee(
        string firstName,
        string lastName,
        string email,
        string department,
        DateTimeOffset hireDate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Department = department;
        HireDate = hireDate;
    }

    public int Id { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Department { get; private set; } = string.Empty;

    public DateTimeOffset HireDate { get; private set; }

    public void Update(
        string firstName,
        string lastName,
        string email,
        string department,
        DateTimeOffset hireDate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Department = department;
        HireDate = hireDate;
    }
}
