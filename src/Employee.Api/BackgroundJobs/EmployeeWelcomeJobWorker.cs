using Employee.Application.Employees;

namespace Employee.Api.BackgroundJobs;

public sealed class EmployeeWelcomeJobWorker(
    EmployeeWelcomeJobQueue jobQueue,
    ILogger<EmployeeWelcomeJobWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in jobQueue.ReadAllAsync(stoppingToken))
        {
            await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);

            logger.LogInformation(
                "Simulated welcome email sent to {Email} for {FirstName}",
                job.Email,
                job.FirstName);
        }
    }
}
