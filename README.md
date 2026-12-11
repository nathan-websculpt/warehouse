# Warehouse

*A multi-tenant warehouse allocation, fulfillment, and reconciliation platform*

**.NET 11 · C# 15 · Aspire 17 · SQLCMD-based database deployment and seed scripts**

- **Transfer correctness:** Atomic, idempotent completion using `SERIALIZABLE` transactions, update locks, and `rowversion` checks; completed requests can be replayed without duplicate stock posting.
- **Database integrity:** Tenant-scoped composite unique keys and foreign keys, quantity constraints, and triggers protecting approved and received transfers.
- **API design:** Asynchronous EF Core queries, parameterized stored-procedure calls through Microsoft.Data.SqlClient, ProblemDetails responses, and validated bidirectional cursor pagination with deterministic ordering and supporting indexes.
- **User interfaces:** Blazor WebAssembly and Razor Pages workflows using shared C# contracts and asynchronous HttpClient calls with cancellation support.
- **Operations and diagnostics:** Aspire orchestration, service discovery, HTTP resilience, database readiness checks, and OpenTelemetry logging, metrics, and tracing. A custom SQL trace processor removes query text, parameter tags, and connection-string tags.
- **Testing:** xUnit integration tests through WebApplicationFactory against SQL Server; unit tests for validation, pagination helpers, and asynchronous client state; and bUnit component tests for UI recovery and retained state.

## Prerequisites

- .NET 11 SDK (11.0.101)
- SQL Server
- sqlcmd (Go implementation - 1.10.0)
- Aspire CLI 17 (17.0.1)

### Install Aspire and sqlcmd

Run the following commands from any directory:

```Powershell
winget install --id Microsoft.Aspire --exact
winget install --id Microsoft.Sqlcmd --exact
```

After installation, open a new terminal and verify the installations:

```Powershell
dotnet --version
aspire --version
sqlcmd --version
```

## Setup

The API needs a `ConnectionStrings:Warehouse` value and database setup

`ConnectionStrings__Warehouse` is the environment-variable alternative

Example (`<database-name>` must match the database created by the setup scripts -- currently `WarehouseDev`):

```powershell
dotnet user-secrets set --project .\src\Warehouse.Api `
  "ConnectionStrings:Warehouse" `
  "Server=localhost;Database=<database-name>;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
```

**NOTE:** `TrustServerCertificate=True` is for local-development only

## Starting fresh

In powershell

```powershell
Set-Location -LiteralPath 'C:\Users\<USER>\github\warehouse\database'

sqlcmd -S 'localhost' -E -b -i '.\bootstrap\001_create_database.sql'
if ($LASTEXITCODE -ne 0) {
    throw 'Database creation failed.'
}

sqlcmd -S 'localhost' -E -b -i '.\deploy\001_deploy.sql'
if ($LASTEXITCODE -ne 0) {
    throw 'Deployment failed.'
}
```

## Starting over

### Warning -- drops database

In powershell

```powershell
Set-Location -LiteralPath 'C:\Users\<USER>\github\warehouse\database'

sqlcmd -S 'localhost' -E -b -i '.\reset\001_reset_database.sql'
if ($LASTEXITCODE -ne 0) {
    throw 'Database reset failed.'
}

sqlcmd -S 'localhost' -E -b -i '.\bootstrap\001_create_database.sql'
if ($LASTEXITCODE -ne 0) {
    throw 'Database creation failed.'
}

sqlcmd -S 'localhost' -E -b -i '.\deploy\001_deploy.sql'
if ($LASTEXITCODE -ne 0) {
    throw 'Deployment failed.'
}
```