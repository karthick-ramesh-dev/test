using EmployeeEntity = Employee.Domain.Entities.Employee;

namespace Employee.Application.Employees;

public sealed class EmployeeService(
    IEmployeeRepository repository,
    IEmployeeWelcomeJobQueue welcomeJobQueue) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var employees = await repository.GetAllAsync(cancellationToken);
        return employees.Select(ToResponse).ToArray();
    }

    public async Task<EmployeeResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        return employee is null ? null : ToResponse(employee);
    }

    public async Task<EmployeeResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        await EnsureEmailIsAvailableAsync(email, null, cancellationToken);

        var employee = new EmployeeEntity(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            email,
            request.Department.Trim(),
            request.HireDate);

        await repository.AddAsync(employee, cancellationToken);
        welcomeJobQueue.Enqueue(new EmployeeWelcomeJob(employee.FirstName, employee.Email));
        return ToResponse(employee);
    }

    public async Task<EmployeeResponse?> UpdateAsync(
        int id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return null;
        }

        var email = request.Email.Trim();
        await EnsureEmailIsAvailableAsync(email, id, cancellationToken);

        employee.Update(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            email,
            request.Department.Trim(),
            request.HireDate);

        await repository.UpdateAsync(employee, cancellationToken);
        return ToResponse(employee);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return false;
        }

        await repository.DeleteAsync(employee, cancellationToken);
        return true;
    }

    private async Task EnsureEmailIsAvailableAsync(
        string email,
        int? excludingEmployeeId,
        CancellationToken cancellationToken)
    {
        if (await repository.EmailExistsAsync(email, excludingEmployeeId, cancellationToken))
        {
            throw new EmployeeEmailAlreadyExistsException();
        }
    }

    private static EmployeeResponse ToResponse(EmployeeEntity employee) =>
        new(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.Department,
            employee.HireDate);
}
