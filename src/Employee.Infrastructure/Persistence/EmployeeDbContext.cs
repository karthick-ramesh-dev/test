using Microsoft.EntityFrameworkCore;
using EmployeeEntity = Employee.Domain.Entities.Employee;

namespace Employee.Infrastructure.Persistence;

public sealed class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
    : DbContext(options)
{
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<EmployeeEntity>();

        employee.HasKey(x => x.Id);
        employee.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        employee.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        employee.Property(x => x.Email)
            .HasMaxLength(320)
            .UseCollation("Latin1_General_100_CI_AS")
            .IsRequired();
        employee.Property(x => x.Department).HasMaxLength(100).IsRequired();
        employee.Property(x => x.HireDate).IsRequired();
        employee.HasIndex(x => x.Email).IsUnique();
    }
}
