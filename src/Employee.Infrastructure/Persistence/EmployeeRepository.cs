using Employee.Application.Employees;
using Microsoft.EntityFrameworkCore;
using EmployeeEntity = Employee.Domain.Entities.Employee;

namespace Employee.Infrastructure.Persistence;

public sealed class EmployeeRepository(EmployeeDbContext dbContext) : IEmployeeRepository
{
    public async Task<IReadOnlyList<EmployeeEntity>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Employees
            .AsNoTracking()
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ToListAsync(cancellationToken);

    public Task<EmployeeEntity?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Employees.FirstOrDefaultAsync(employee => employee.Id == id, cancellationToken);

    public Task<bool> EmailExistsAsync(
        string email,
        int? excludingEmployeeId,
        CancellationToken cancellationToken) =>
        dbContext.Employees.AnyAsync(
            employee =>
                employee.Email == email &&
                (!excludingEmployeeId.HasValue || employee.Id != excludingEmployeeId.Value),
            cancellationToken);

    public async Task AddAsync(EmployeeEntity employee, CancellationToken cancellationToken)
    {
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(EmployeeEntity employee, CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(EmployeeEntity employee, CancellationToken cancellationToken)
    {
        dbContext.Employees.Remove(employee);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
