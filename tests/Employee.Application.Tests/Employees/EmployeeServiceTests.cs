using Employee.Application.Employees;
using EmployeeEntity = Employee.Domain.Entities.Employee;

namespace Employee.Application.Tests.Employees;

public sealed class EmployeeServiceTests
{
    private static readonly DateTimeOffset HireDate =
        new(2024, 1, 15, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetAllAsync_ReturnsEmployeeResponses()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Jordan", "Lee", "jordan@example.com", "Engineering", HireDate));
        var service = new EmployeeService(repository, new FakeEmployeeWelcomeJobQueue());

        var employees = await service.GetAllAsync(CancellationToken.None);

        var employee = Assert.Single(employees);
        Assert.Equal("Jordan", employee.FirstName);
        Assert.Equal("jordan@example.com", employee.Email);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsEmployeeWhenFound()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Jordan", "Lee", "jordan@example.com", "Engineering", HireDate));
        var service = new EmployeeService(repository, new FakeEmployeeWelcomeJobQueue());

        var employee = await service.GetByIdAsync(1, CancellationToken.None);

        Assert.NotNull(employee);
        Assert.Equal("Lee", employee.LastName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenMissing()
    {
        var service = new EmployeeService(new FakeEmployeeRepository(), new FakeEmployeeWelcomeJobQueue());

        var employee = await service.GetByIdAsync(42, CancellationToken.None);

        Assert.Null(employee);
    }

    [Fact]
    public async Task CreateAsync_AddsEmployeeAndReturnsResponse()
    {
        var repository = new FakeEmployeeRepository();
        var welcomeJobQueue = new FakeEmployeeWelcomeJobQueue();
        var service = new EmployeeService(repository, welcomeJobQueue);

        var employee = await service.CreateAsync(CreateRequest(), CancellationToken.None);

        Assert.Equal("Jordan", employee.FirstName);
        Assert.Equal("jordan@example.com", employee.Email);
        Assert.Single(repository.Employees);
        Assert.Equal(
            new EmployeeWelcomeJob("Jordan", "jordan@example.com"),
            Assert.Single(welcomeJobQueue.Jobs));
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenEmailAlreadyExists()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Alex", "Kim", "jordan@example.com", "Sales", HireDate));
        var welcomeJobQueue = new FakeEmployeeWelcomeJobQueue();
        var service = new EmployeeService(repository, welcomeJobQueue);

        await Assert.ThrowsAsync<EmployeeEmailAlreadyExistsException>(
            () => service.CreateAsync(CreateRequest(), CancellationToken.None));

        Assert.Single(repository.Employees);
        Assert.Empty(welcomeJobQueue.Jobs);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesEmployeeAndAllowsItsExistingEmail()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Jordan", "Lee", "jordan@example.com", "Engineering", HireDate));
        var service = new EmployeeService(repository, new FakeEmployeeWelcomeJobQueue());
        var request = new UpdateEmployeeRequest
        {
            FirstName = "Jordan",
            LastName = "Lee",
            Email = "jordan@example.com",
            Department = "Platform",
            HireDate = HireDate
        };

        var updated = await service.UpdateAsync(1, request, CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal("Platform", updated.Department);
        Assert.Equal("Platform", repository.Employees[0].Department);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenEmployeeIsMissing()
    {
        var service = new EmployeeService(new FakeEmployeeRepository(), new FakeEmployeeWelcomeJobQueue());

        var result = await service.UpdateAsync(42, UpdateRequest(), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsWhenAnotherEmployeeUsesEmail()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Jordan", "Lee", "jordan@example.com", "Engineering", HireDate));
        repository.Seed(new EmployeeEntity("Alex", "Kim", "alex@example.com", "Sales", HireDate));
        var service = new EmployeeService(repository, new FakeEmployeeWelcomeJobQueue());

        await Assert.ThrowsAsync<EmployeeEmailAlreadyExistsException>(
            () => service.UpdateAsync(
                1,
                UpdateRequest(email: "alex@example.com"),
                CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_RemovesExistingEmployee()
    {
        var repository = new FakeEmployeeRepository();
        repository.Seed(new EmployeeEntity("Jordan", "Lee", "jordan@example.com", "Engineering", HireDate));
        var service = new EmployeeService(repository, new FakeEmployeeWelcomeJobQueue());

        var deleted = await service.DeleteAsync(1, CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(repository.Employees);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenEmployeeIsMissing()
    {
        var service = new EmployeeService(new FakeEmployeeRepository(), new FakeEmployeeWelcomeJobQueue());

        var deleted = await service.DeleteAsync(42, CancellationToken.None);

        Assert.False(deleted);
    }

    private static CreateEmployeeRequest CreateRequest() => new()
    {
        FirstName = " Jordan ",
        LastName = " Lee ",
        Email = " jordan@example.com ",
        Department = " Engineering ",
        HireDate = HireDate
    };

    private static UpdateEmployeeRequest UpdateRequest(string email = "jordan@example.com") => new()
    {
        FirstName = "Jordan",
        LastName = "Lee",
        Email = email,
        Department = "Platform",
        HireDate = HireDate
    };

    private sealed class FakeEmployeeWelcomeJobQueue : IEmployeeWelcomeJobQueue
    {
        public List<EmployeeWelcomeJob> Jobs { get; } = [];

        public void Enqueue(EmployeeWelcomeJob job) => Jobs.Add(job);
    }

    private sealed class FakeEmployeeRepository : IEmployeeRepository
    {
        private readonly Dictionary<EmployeeEntity, int> _ids = [];
        private int _nextId;

        public List<EmployeeEntity> Employees { get; } = [];

        public Task<IReadOnlyList<EmployeeEntity>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<EmployeeEntity>>(Employees.ToArray());

        public Task<EmployeeEntity?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult(Employees.FirstOrDefault(employee => _ids[employee] == id));

        public Task<bool> EmailExistsAsync(
            string email,
            int? excludingEmployeeId,
            CancellationToken cancellationToken)
        {
            var exists = Employees.Any(employee =>
                employee.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                (!excludingEmployeeId.HasValue ||
                 _ids[employee] != excludingEmployeeId.Value));
            return Task.FromResult(exists);
        }

        public Task AddAsync(EmployeeEntity employee, CancellationToken cancellationToken)
        {
            Seed(employee);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(EmployeeEntity employee, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task DeleteAsync(EmployeeEntity employee, CancellationToken cancellationToken)
        {
            Employees.Remove(employee);
            _ids.Remove(employee);
            return Task.CompletedTask;
        }

        public void Seed(EmployeeEntity employee)
        {
            Employees.Add(employee);
            _ids.Add(employee, ++_nextId);
        }
    }
}
