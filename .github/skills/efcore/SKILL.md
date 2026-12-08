---
name: efcore
description: Use for Entity Framework Core model, entity, relationship, table, column, index, or database schema changes. Builds the project, creates an EF Core migration, and updates the database.
---

# EF Core schema change workflow

Use this skill whenever an entity, `DbContext`, relationship, table, column, key, index, or other EF Core model configuration changes.

## Required workflow

1. Inspect the solution and identify:
   - The application project (`*.csproj`).
   - The project containing the EF Core `DbContext`.
   - The startup project used to load configuration and the database connection string.
   - The existing migrations directory and the configured database provider.
2. Verify that the project has the required EF Core packages and that the `dotnet ef` command is available. If they are missing, report the exact prerequisite instead of silently changing package versions.
3. Build before creating a migration:

   ```powershell
   dotnet build <project>.csproj
   ```

   Do not continue if the build fails.
4. Check whether the model has pending changes. If there are no changes, do not create an empty migration and report that the database update was skipped.
5. Create a migration in the existing migrations directory. Use the user-provided migration name when available; otherwise derive a descriptive PascalCase name from the changed entities and append a timestamp only when needed for uniqueness:

   ```powershell
   dotnet ef migrations add <MigrationName> --project <context-project>.csproj --startup-project <startup-project>.csproj
   ```
6. Update the configured database only after migration creation succeeds:

   ```powershell
   dotnet ef database update --project <context-project>.csproj --startup-project <startup-project>.csproj
   ```
7. Report the build result, migration name and path, applied database migration, and any warnings. Never claim that the database was updated unless the command completed successfully.

## Project-specific defaults

- Target framework: `net10.0`.
- Application project: `App1/App1.csproj` unless the solution structure changes.
- Use PowerShell-compatible commands.
- Prefer the existing `DbContext`, migrations folder, connection string, and EF Core provider. Do not introduce a second context or provider.
- Use `--context <DbContextName>` when more than one context exists.
- If no `DbContext`, provider, connection string, or EF Core tooling is configured, stop and explain what must be configured before a migration can be created.

## Safety rules

- Do not use `EnsureCreated()` as a replacement for migrations.
- Do not delete or rewrite existing migrations to resolve a model change.
- Do not use `migration remove`, `database drop`, or destructive SQL without explicit user instruction.
- If the database update fails, preserve the generated migration, report the error, and do not retry with destructive options.
- If the database is production or the connection target is unclear, stop before `database update` and request confirmation.
