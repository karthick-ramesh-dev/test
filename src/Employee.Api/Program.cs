using Employee.Api.BackgroundJobs;
using Employee.Api.Exceptions;
using Employee.Application.Employees;
using Employee.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<EmployeeExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString("EmployeeDatabase")
    ?? throw new InvalidOperationException("The EmployeeDatabase connection string is missing.");

builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddSingleton<EmployeeWelcomeJobQueue>();
builder.Services.AddSingleton<IEmployeeWelcomeJobQueue>(
    services => services.GetRequiredService<EmployeeWelcomeJobQueue>());
builder.Services.AddHostedService<EmployeeWelcomeJobWorker>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();

public partial class Program
{
}
