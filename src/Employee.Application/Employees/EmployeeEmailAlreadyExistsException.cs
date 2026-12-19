namespace Employee.Application.Employees;

public sealed class EmployeeEmailAlreadyExistsException()
    : Exception("An employee with this email address already exists.");
