namespace Employee.Application.Employees;

public interface IEmployeeWelcomeJobQueue
{
    void Enqueue(EmployeeWelcomeJob job);
}
