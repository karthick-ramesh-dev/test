# Employee API

A .NET 10 employee CRUD API organized using Clean Architecture.

## Architecture

- **Employee.Domain** — employee entity and business behavior.
- **Employee.Application** — CRUD use cases, request/response types, and repository contract.
- **Employee.Infrastructure** — SQL Server persistence and repository implementation.
- **Employee.Api** — ASP.NET Core controllers, dependency injection, and HTTP error handling.

Dependencies point inward: the API and infrastructure depend on application/domain abstractions; the domain has no project dependencies.

## Connection strings and secrets

The API uses the `ConnectionStrings:EmployeeDatabase` setting. Non-secret defaults (server, database, and login name) are in [appsettings.json](./src/Employee.Api/appsettings.json); the password is deliberately not stored there.

### Local development: .NET User Secrets

The API project has a `UserSecretsId` in [Employee.Api.csproj](./src/Employee.Api/Employee.Api.csproj). .NET uses that ID to associate this project with a local `secrets.json` file outside the repository. User Secrets are intended for development and are **not encrypted**.

Set or replace the local connection string from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:EmployeeDatabase" "Server=localhost,1433;Database=Employee;User Id=SA;Password=<your-local-password>;TrustServerCertificate=True" --project src/Employee.Api/Employee.Api.csproj
```

The project is already initialized, so `dotnet user-secrets init` is not needed. To check the entry or remove it:

```bash
dotnet user-secrets list --project src/Employee.Api/Employee.Api.csproj
dotnet user-secrets remove "ConnectionStrings:EmployeeDatabase" --project src/Employee.Api/Employee.Api.csproj
```

`list` prints secret values; do not share its output. On macOS/Linux the file is under `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`; on Windows it is under `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`.

### How the API loads the setting

[Program.cs](./src/Employee.Api/Program.cs) calls `WebApplication.CreateBuilder(args)` and reads the value with `builder.Configuration.GetConnectionString("EmployeeDatabase")`. ASP.NET Core loads User Secrets in the Development environment. The `http` launch profile sets Development, so the local secret is available when running with the command below.

### Production

Do not deploy the User Secrets file or put credentials in `appsettings.json`, source control, or a Dockerfile. Store the production connection string in your hosting platform's secret manager (for example, Azure Key Vault, AWS Secrets Manager, or Google Secret Manager), and configure the platform to provide it to the process as:

```text
ConnectionStrings__EmployeeDatabase
```

The double underscore maps to the configuration colon (`ConnectionStrings:EmployeeDatabase`). ASP.NET Core loads environment variables automatically, so injecting this setting requires no code change. If integrating a vault directly instead of having the platform inject the value, add and configure that provider in the application.

Use the production SQL Server's reachable host name rather than `localhost` (`localhost` means the app machine/container itself). Use a dedicated database account with only the permissions the app needs, not `SA`, and configure encrypted SQL connections according to your server's certificate setup.

### EF Core migrations

The initial EF Core migration is included in the repository and has been applied to the local `Employee` database. In Development, apply pending migrations with:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project src/Employee.Infrastructure/Employee.Infrastructure.csproj --startup-project src/Employee.Api/Employee.Api.csproj
```

When the employee model changes, create and apply a migration:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef migrations add <MigrationName> --project src/Employee.Infrastructure/Employee.Infrastructure.csproj --startup-project src/Employee.Api/Employee.Api.csproj --output-dir Persistence/Migrations
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project src/Employee.Infrastructure/Employee.Infrastructure.csproj --startup-project src/Employee.Api/Employee.Api.csproj
```

For production, generate an idempotent SQL migration script and apply it through a controlled deployment process using credentials from the deployment secret manager. Do not grant the running API broad schema-change permissions or automatically run migrations at application startup.

These commands target only the `Employee` database; they do not modify or drop the `Restaurant` database.

## Run

```bash
dotnet run --project src/Employee.Api/Employee.Api.csproj --launch-profile http
```

Scalar is available at [http://localhost:5183/scalar](http://localhost:5183/scalar) and the OpenAPI document at [http://localhost:5183/openapi/v1.json](http://localhost:5183/openapi/v1.json) while running in Development.

Run the unit tests with:

```bash
dotnet test EmployeeApi.slnx
```

The unit tests use an isolated fake repository and do not write to SQL Server. To add a persistent employee to the `Employee` database, use the create request in [Employee.Api.http](./src/Employee.Api/Employee.Api.http).

## Employee endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/employees` | List employees |
| GET | `/api/employees/{id}` | Get one employee |
| POST | `/api/employees` | Create an employee |
| PUT | `/api/employees/{id}` | Update an employee |
| DELETE | `/api/employees/{id}` | Delete an employee |

Use [Employee.Api.http](./src/Employee.Api/Employee.Api.http) for example requests. Duplicate email addresses return `409 Conflict`; missing employees return `404 Not Found`.
