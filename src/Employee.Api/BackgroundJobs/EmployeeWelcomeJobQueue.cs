using System.Threading.Channels;
using Employee.Application.Employees;

namespace Employee.Api.BackgroundJobs;

public sealed class EmployeeWelcomeJobQueue : IEmployeeWelcomeJobQueue
{
    private readonly Channel<EmployeeWelcomeJob> _jobs =
        Channel.CreateUnbounded<EmployeeWelcomeJob>();

    public void Enqueue(EmployeeWelcomeJob job)
    {
        if (!_jobs.Writer.TryWrite(job))
        {
            throw new InvalidOperationException("The employee welcome job could not be queued.");
        }
    }

    public IAsyncEnumerable<EmployeeWelcomeJob> ReadAllAsync(CancellationToken cancellationToken) =>
        _jobs.Reader.ReadAllAsync(cancellationToken);
}
