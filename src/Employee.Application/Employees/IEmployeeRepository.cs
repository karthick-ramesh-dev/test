using EmployeeEntity = Employee.Domain.Entities.Employee;

namespace Employee.Application.Employees;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<EmployeeEntity>> GetAllAsync(CancellationToken cancellationToken);

    Task<EmployeeEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(
        string email,
        int? excludingEmployeeId,
        CancellationToken cancellationToken);

    Task AddAsync(EmployeeEntity employee, CancellationToken cancellationToken);

    Task UpdateAsync(EmployeeEntity employee, CancellationToken cancellationToken);

    Task DeleteAsync(EmployeeEntity employee, CancellationToken cancellationToken);
}
