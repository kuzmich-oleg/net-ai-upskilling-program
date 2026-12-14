# Solution Architecture Template (.NET, layered)

A self-contained guide for setting up the skeleton of a new .NET Web API solution. Everything needed is in this file: structure, packages, full file contents, migration and test setup. No access to any other codebase is required.

**Contents**

1. [How to use this document](#1-how-to-use-this-document)
2. [Architecture overview](#2-architecture-overview)
3. [Root files and packages](#3-root-files-and-packages)
4. [Common](#4-common-required)
5. [Domain](#5-domain-required)
6. [Application](#6-application-required)
7. [DataAccess](#7-dataaccess-required)
8. [WebAPI](#8-webapi-required)
9. [Migrations](#9-migrations)
10. [Testing](#10-testing-recommended)
11. [Infrastructure](#11-infrastructure-optional)
12. [Containerization](#12-containerization-optional)
13. [Central package management](#13-central-package-management)
14. [Object mapping](#14-object-mapping)
15. [Checklists](#15-checklists)

---

## 1. How to use this document

### 1.1 Placeholders

Replace these in **file paths and file contents**. Replacement is case-sensitive.

| Placeholder | Meaning | Example |
|---|---|---|
| `{Solution}` | Solution name and root namespace (PascalCase, valid C# identifier) | `BeautyShop` |
| `{Entity}` | First business entity, singular | `Product` |
| `{Entities}` | Same, plural | `Products` |
| `{entity}` | Singular, camelCase (variables) | `product` |
| `{entities}` | Plural, lowercase (routes, variables) | `products` |
| `{DbSchema}` | Database schema and database name | `BeautyShop` |
| `{ConnectionName}` | Connection string name | `BeautyShopDb` |

Only these seven tokens are placeholders. Other braces (`{id}`, `{key}`) are real code.

Avoid entity names that collide with C# keywords or common BCL types (`Event`, `Task`, `File`, `Attribute`).

### 1.2 Conventions of this document

- A block preceded by **File:** is a complete file. Create it at that path, relative to the solution root.
- **File (infrastructure):** and **File (docker):** belong to optional parts. An infrastructure file with the same path as a required file **replaces** it.
- One sample entity `{Entity}` runs through every layer so the chain is complete from HTTP to database. Rename or extend it for the real domain.

### 1.3 Prerequisites

- .NET SDK 10 or later (target framework `net10.0`, `.slnx` solution format).
- SQL Server reachable for running the API (local install, LocalDB, or a container). Not needed for build, migration creation or unit tests.
- Docker or Podman only for integration tests and the optional containerization.

---

## 2. Architecture overview

### 2.1 Projects

| Project | Required | Responsibility |
|---|---|---|
| `{Solution}.Common` | Yes | Cross-layer primitives: paging types, config binding, small extensions. |
| `{Solution}.Domain` | Yes | Domain models, enums, business rules. Pure in-memory logic, no I/O. |
| `{Solution}.Application` | Yes | Use cases: query and command services. Declares repository and external-service interfaces. |
| `{Solution}.DataAccess` | Yes | EF Core: entities, configurations, mappers, repositories, migrations. |
| `{Solution}.WebAPI` | Yes | HTTP host and composition root: controllers, request and response models. |
| `{Solution}.Infrastructure` | Optional | Implementations of external concerns: cache, message broker, email, file storage. |

### 2.2 Dependency direction

```
WebAPI ──────────> Application ──────> Domain
   │                  ▲    ▲             ▲
   ├──> DataAccess ───┘    │             │
   │        └──────────────┼─────────────┘
   └──> Infrastructure ────┘   (optional)

Common: referenced by any project; references no other project.
```

| Project | References |
|---|---|
| Common | none |
| Domain | Common |
| Application | Domain, Common |
| DataAccess | Application, Domain, Common |
| Infrastructure | Application, Common |
| WebAPI | Application, Domain, Common, DataAccess, Infrastructure |

Rules:

- Domain never references Application, DataAccess, Infrastructure or WebAPI.
- Application never references DataAccess or Infrastructure. It depends on **interfaces it declares**, which outer layers implement.
- DataAccess and Infrastructure never reference each other.
- Only WebAPI knows all layers, and only to register them.

### 2.3 Folder structure

```
{Solution}/
├── {Solution}.slnx
├── Directory.Build.props
├── Directory.Packages.props
├── .editorconfig
├── .gitignore
├── src/
│   ├── {Solution}.Common/
│   │   ├── Configurations/            IConfig, config classes shared by hosts
│   │   │   └── Extensions/
│   │   ├── Extensions/
│   │   ├── OffsetPage.cs
│   │   └── PagedResult.cs
│   ├── {Solution}.Domain/
│   │   ├── Extensions/                RegisterDomain()
│   │   ├── Interfaces/Services/
│   │   ├── Models/
│   │   └── Services/
│   ├── {Solution}.Application/
│   │   ├── Extensions/                RegisterApplication()
│   │   ├── Interfaces/
│   │   │   ├── Repositories/          I{Entity}ReadRepository, I{Entity}WriteRepository
│   │   │   └── Services/
│   │   │       ├── Queries/
│   │   │       └── Commands/
│   │   └── Services/
│   │       └── {Entities}/            one folder per feature
│   │           └── Models/            commands, query parameters
│   ├── {Solution}.DataAccess/
│   │   ├── Configurations/            options classes of this layer
│   │   ├── Entities/
│   │   │   └── Abstractions/
│   │   ├── EntityConfigurations/
│   │   ├── Extensions/                RegisterDataAccess()
│   │   ├── Mappers/
│   │   ├── Migrations/                generated
│   │   ├── Repositories/{Entities}/
│   │   └── SeedData/
│   ├── {Solution}.WebAPI/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   │   ├── {Entities}/
│   │   │   └── Mappers/
│   │   └── Properties/
│   └── {Solution}.Infrastructure/     optional, one folder per concern
└── tests/
    ├── {Solution}.DataAccess.UnitTests/
    ├── {Solution}.WebAPI.UnitTests/
    └── {Solution}.WebAPI.IntegrationTests/
```

### 2.4 Naming

| Element | Convention | Example |
|---|---|---|
| Project | `{Solution}.{Layer}` | `{Solution}.DataAccess` |
| Test project | `{Solution}.{Layer}.{Unit or Integration}Tests` | `{Solution}.WebAPI.UnitTests` |
| Domain model | singular noun | `{Entity}` |
| EF entity | `{Entity}Entity` | `{Entity}Entity` |
| EF configuration | `{Entity}EntityConfiguration` | |
| Table and DbSet | plural | `{Entities}` |
| Repositories | `{Entity}ReadRepository`, `{Entity}WriteRepository` | |
| Application services | `{Entity}QueryService`, `{Entity}CommandService` | |
| Domain services | `{Entities}Service` | |
| Commands and query parameters | `{Verb}{Entity}Command`, `{Entities}QueryParams` | `Create{Entity}Command` |
| API models | `{Verb}{Entity}Request`, `{Entity}Response` | |
| Controller and route | `{Entities}Controller`, `[Route("{entities}")]` | |
| DI entry point | `Register{Layer}()` in `Extensions/ServiceCollectionExtensions.cs` | `RegisterDataAccess()` |
| Test method | `Method_Condition_ExpectedResult` | `GetByIdAsync_EntityDoesNotExist_ReturnsNull` |
| Namespace | matches the folder path | |

---

## 3. Root files and packages

**File: `{Solution}.slnx`**

```xml
<Solution>
  <Folder Name="/SolutionItems/">
    <File Path=".editorconfig" />
    <File Path=".gitignore" />
    <File Path="Directory.Build.props" />
    <File Path="Directory.Packages.props" />
  </Folder>
  <Folder Name="/Tests/">
    <Project Path="tests/{Solution}.DataAccess.UnitTests/{Solution}.DataAccess.UnitTests.csproj" />
    <Project Path="tests/{Solution}.WebAPI.IntegrationTests/{Solution}.WebAPI.IntegrationTests.csproj" />
    <Project Path="tests/{Solution}.WebAPI.UnitTests/{Solution}.WebAPI.UnitTests.csproj" />
  </Folder>
  <Project Path="src/{Solution}.Application/{Solution}.Application.csproj" />
  <Project Path="src/{Solution}.Common/{Solution}.Common.csproj" />
  <Project Path="src/{Solution}.DataAccess/{Solution}.DataAccess.csproj" />
  <Project Path="src/{Solution}.Domain/{Solution}.Domain.csproj" />
  <Project Path="src/{Solution}.WebAPI/{Solution}.WebAPI.csproj" />
</Solution>
```

Shared build settings live here only, so project files stay minimal.

**File: `Directory.Build.props`**

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>latest</LangVersion>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
    <CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>
  </PropertyGroup>
</Project>
```

### 3.1 Packages

Versions below are a known working set. Newer patch versions are fine; keep all `Microsoft.EntityFrameworkCore.*` packages and the `dotnet-ef` tool on the same version.

**File: `Directory.Packages.props`**

```xml
<Project>
  <ItemGroup>
    <!-- Web -->
    <PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="10.0.16" />
    <PackageVersion Include="Swashbuckle.AspNetCore.SwaggerUI" Version="10.1.7" />
    <!-- EF -->
    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.16" />
    <PackageVersion Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.16" />
    <!-- Common extensions -->
    <PackageVersion Include="Microsoft.Extensions.Configuration.Abstractions" Version="10.0.16" />
    <PackageVersion Include="Microsoft.Extensions.DependencyInjection.Abstractions" Version="10.0.16" />
    <PackageVersion Include="Microsoft.Extensions.Options" Version="10.0.16" />
    <PackageVersion Include="Microsoft.Extensions.Options.ConfigurationExtensions" Version="10.0.16" />
    <PackageVersion Include="Microsoft.Extensions.Options.DataAnnotations" Version="10.0.16" />
    <!-- Mapping -->
    <PackageVersion Include="Riok.Mapperly" Version="4.3.1" />
    <!-- Tests -->
    <PackageVersion Include="Alba" Version="8.5.2" />
    <PackageVersion Include="coverlet.collector" Version="6.0.4" />
    <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageVersion Include="Moq" Version="4.20.72" />
    <PackageVersion Include="Testcontainers.MsSql" Version="4.17.0" />
    <PackageVersion Include="xunit" Version="2.9.3" />
    <PackageVersion Include="xunit.runner.visualstudio" Version="3.1.4" />
    <!-- Optional infrastructure: remove if not used -->
    <PackageVersion Include="Azure.Messaging.ServiceBus" Version="7.20.1" />
    <PackageVersion Include="Microsoft.Extensions.Caching.Hybrid" Version="10.5.0" />
    <PackageVersion Include="Microsoft.Extensions.Caching.Postgres" Version="1.2.2" />
  </ItemGroup>
</Project>
```

| Package | Used by | Purpose |
|---|---|---|
| `Microsoft.Extensions.DependencyInjection.Abstractions` | Common (flows to all) | `IServiceCollection` |
| `Microsoft.Extensions.Configuration.Abstractions` | Common | `IConfiguration` |
| `Microsoft.Extensions.Options`, `.ConfigurationExtensions`, `.DataAnnotations` | Common | options binding and validation |
| `Microsoft.EntityFrameworkCore`, `.SqlServer` | DataAccess | ORM and SQL Server provider |
| `Microsoft.EntityFrameworkCore.Design` | DataAccess | **required for migrations** |
| `Microsoft.EntityFrameworkCore.Tools` | DataAccess | Visual Studio Package Manager Console commands |
| `Riok.Mapperly` | DataAccess, WebAPI | source-generated mappers |
| `Microsoft.AspNetCore.OpenApi`, `Swashbuckle.AspNetCore.SwaggerUI` | WebAPI | OpenAPI document and Swagger UI |
| `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `coverlet.collector` | all tests | test framework, runner, coverage |
| `Moq` | unit tests | mocking |
| `Microsoft.EntityFrameworkCore.InMemory` | DataAccess tests | in-memory database |
| `Alba`, `Testcontainers.MsSql` | integration tests | HTTP scenarios, real SQL Server |
| `Azure.Messaging.ServiceBus` | Infrastructure | messaging |
| `Microsoft.Extensions.Caching.Hybrid`, `.Postgres` | Infrastructure | two-level cache |

### 3.2 Code style

**File: `.editorconfig`**

```ini
root = true

[*]
indent_style = space

[*.{csproj,props,targets,slnx,xml,config,json,yml}]
indent_size = 2

[*.cs]
indent_size = 4
tab_width = 4
end_of_line = crlf
insert_final_newline = true
charset = utf-8-bom

# Namespaces and usings
csharp_style_namespace_declarations = file_scoped:error
dotnet_style_namespace_match_folder = true:error
csharp_using_directive_placement = outside_namespace:error

# var, braces, new lines
csharp_style_var_for_built_in_types = true:error
csharp_style_var_when_type_is_apparent = true:error
csharp_style_var_elsewhere = true:warning
csharp_prefer_braces = when_multiline:warning
csharp_new_line_before_open_brace = all
dotnet_style_operator_placement_when_wrapping = beginning_of_line

# Expressions and null handling
csharp_style_implicit_object_creation_when_type_is_apparent = true:error
csharp_style_prefer_switch_expression = true:error
csharp_style_prefer_pattern_matching = true:warning
dotnet_style_coalesce_expression = true:error
dotnet_style_null_propagation = true:error
dotnet_style_prefer_is_null_check_over_reference_equality_method = true:error
dotnet_style_object_initializer = true:error
dotnet_style_collection_initializer = true:warning
dotnet_style_readonly_field = true:suggestion

# Naming styles
dotnet_naming_style.pascal.capitalization = pascal_case
dotnet_naming_style.camel.capitalization = camel_case
dotnet_naming_style.underscore_camel.capitalization = camel_case
dotnet_naming_style.underscore_camel.required_prefix = _
dotnet_naming_style.interface_i.capitalization = pascal_case
dotnet_naming_style.interface_i.required_prefix = I
dotnet_naming_style.async_suffix.capitalization = pascal_case
dotnet_naming_style.async_suffix.required_suffix = Async

# Naming symbols
dotnet_naming_symbols.constants.applicable_kinds = field
dotnet_naming_symbols.constants.required_modifiers = const
dotnet_naming_symbols.private_fields.applicable_kinds = field
dotnet_naming_symbols.private_fields.applicable_accessibilities = private
dotnet_naming_symbols.interfaces.applicable_kinds = interface
dotnet_naming_symbols.async_methods.applicable_kinds = method
dotnet_naming_symbols.async_methods.required_modifiers = async
dotnet_naming_symbols.types_and_members.applicable_kinds = class, struct, enum, property, method, event
dotnet_naming_symbols.parameters.applicable_kinds = parameter

# Naming rules (first match wins)
dotnet_naming_rule.constants_pascal.symbols = constants
dotnet_naming_rule.constants_pascal.style = pascal
dotnet_naming_rule.constants_pascal.severity = suggestion
dotnet_naming_rule.private_fields_underscore.symbols = private_fields
dotnet_naming_rule.private_fields_underscore.style = underscore_camel
dotnet_naming_rule.private_fields_underscore.severity = error
dotnet_naming_rule.interfaces_i.symbols = interfaces
dotnet_naming_rule.interfaces_i.style = interface_i
dotnet_naming_rule.interfaces_i.severity = suggestion
dotnet_naming_rule.async_methods_suffix.symbols = async_methods
dotnet_naming_rule.async_methods_suffix.style = async_suffix
dotnet_naming_rule.async_methods_suffix.severity = error
dotnet_naming_rule.types_pascal.symbols = types_and_members
dotnet_naming_rule.types_pascal.style = pascal
dotnet_naming_rule.types_pascal.severity = error
dotnet_naming_rule.parameters_camel.symbols = parameters
dotnet_naming_rule.parameters_camel.style = camel
dotnet_naming_rule.parameters_camel.severity = error

[**/Migrations/*.cs]
generated_code = true

[tests/**/*.cs]
dotnet_diagnostic.CA1707.severity = none
dotnet_diagnostic.IDE1006.severity = none
```

These rules apply in the IDE and with `dotnet format`. Add `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` to `Directory.Build.props` to enforce them in builds too.

**General code style**

- Service and repository implementations are `internal sealed`; their interfaces are `public`.
- Dependencies are injected through the constructor into `private readonly _camelCase` fields.
- Every I/O method is async, ends with `Async`, and takes a `CancellationToken` as its last parameter.
- Data carriers (domain models, commands, requests, responses) are `sealed record`.

Create `.gitignore` with `dotnet new gitignore`.

---

## 4. Common (required)

**Purpose:** small, business-agnostic primitives shared by layers. **References:** no projects.

Put something here only if two or more layers need it and it carries no business rules.

**File: `src/{Solution}.Common/{Solution}.Common.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Configuration.Abstractions" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" />
    <PackageReference Include="Microsoft.Extensions.Options" />
    <PackageReference Include="Microsoft.Extensions.Options.ConfigurationExtensions" />
    <PackageReference Include="Microsoft.Extensions.Options.DataAnnotations" />
  </ItemGroup>

</Project>
```

### 4.1 Configuration binding

Every settings section gets a class that implements `IConfig` and is registered with `RegisterConfiguration<T>()`. It binds the section, validates data annotations and fails at startup if invalid. Consume it through `IOptions<T>`.

**File: `src/{Solution}.Common/Configurations/IConfig.cs`**

```csharp
namespace {Solution}.Common.Configurations;

public interface IConfig
{
    static abstract string SectionName { get; }
}
```

**File: `src/{Solution}.Common/Configurations/Extensions/ServiceCollectionExtensions.cs`**

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace {Solution}.Common.Configurations.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterConfiguration<TConfig>(this IServiceCollection services)
        where TConfig : class, IConfig
    {
        services
            .AddOptions<TConfig>()
            .BindConfiguration(TConfig.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
```

Example of a config class (create only when such a section exists):

```csharp
public sealed class SmtpConfiguration : IConfig
{
    public static string SectionName => "Smtp";

    [Required]
    public required string Host { get; init; }

    [Range(1, 65535)]
    public int Port { get; init; }
}
```

Place a config class in the layer that consumes it. Put it in Common only when several hosts or layers share it. The C# `required` keyword does **not** validate bound values; use `[Required]`.

### 4.2 Paging and mapping helpers

**File: `src/{Solution}.Common/OffsetPage.cs`**

```csharp
namespace {Solution}.Common;

public sealed record OffsetPage(int PageNumber, int PageSize);
```

**File: `src/{Solution}.Common/PagedResult.cs`**

```csharp
namespace {Solution}.Common;

public class PagedResult<T> where T : class
{
    public int TotalCount { get; init; }

    public int TotalPages { get; init; }

    public OffsetPage OffsetPage { get; init; }

    public IReadOnlyCollection<T> Items { get; init; }

    public PagedResult(int totalCount, OffsetPage offsetPage, IReadOnlyCollection<T> items)
    {
        TotalCount = totalCount;
        OffsetPage = offsetPage;
        Items = items;
        TotalPages = offsetPage.PageSize == 0
            ? 0
            : (int)Math.Ceiling((double)totalCount / offsetPage.PageSize);
    }
}
```

**File: `src/{Solution}.Common/Extensions/MappingExtensions.cs`**

```csharp
namespace {Solution}.Common.Extensions;

public static class MappingExtensions
{
    public static TResult? MapIfNotNull<TSource, TResult>(this TSource? source, Func<TSource, TResult> mapFunc)
        where TSource : class
        where TResult : class
        => source is null ? null : mapFunc(source);

    public static List<TResult> MapToList<TSource, TResult>(
        this IEnumerable<TSource> source,
        Func<TSource, TResult> mapFunc)
        where TSource : class
        where TResult : class
        => [.. source.Select(mapFunc)];

    public static TResult[] MapToArray<TSource, TResult>(
        this IEnumerable<TSource> source,
        Func<TSource, TResult> mapFunc)
        where TSource : class
        where TResult : class
        => [.. source.Select(mapFunc)];
}
```

---

## 5. Domain (required)

**Purpose:** the business model and its rules. **References:** Common only.

Rules:

- Models are `sealed record` types inheriting `DomainModelBase`. They know nothing about EF Core or HTTP.
- Enums start at `1`, so that an unset value (`0`) is detectable.
- Rules that change state (status transitions, calculations across several models) live in domain services. They mutate objects in memory and **never do I/O**; Application loads and saves.
- A domain service returns `bool` or `null` for a rule violation instead of throwing.

**File: `src/{Solution}.Domain/{Solution}.Domain.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <ProjectReference Include="..\{Solution}.Common\{Solution}.Common.csproj" />
  </ItemGroup>

</Project>
```

**File: `src/{Solution}.Domain/Models/DomainModelBase.cs`**

```csharp
namespace {Solution}.Domain.Models;

public abstract record DomainModelBase
{
    public Guid Id { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastModifiedAt { get; set; }
}
```

**File: `src/{Solution}.Domain/Models/{Entity}Status.cs`**

```csharp
namespace {Solution}.Domain.Models;

public enum {Entity}Status
{
    Draft = 1,

    Active = 2,

    Archived = 3
}
```

**File: `src/{Solution}.Domain/Models/{Entity}.cs`**

```csharp
namespace {Solution}.Domain.Models;

public sealed record {Entity} : DomainModelBase
{
    public required string Name { get; set; }

    public {Entity}Status Status { get; set; }
}
```

**File: `src/{Solution}.Domain/Interfaces/Services/I{Entities}Service.cs`**

```csharp
using {Solution}.Domain.Models;

namespace {Solution}.Domain.Interfaces.Services;

public interface I{Entities}Service
{
    {Entity} Create(string name);

    bool Activate({Entity} {entity});
}
```

**File: `src/{Solution}.Domain/Services/{Entities}Service.cs`**

```csharp
using {Solution}.Domain.Interfaces.Services;
using {Solution}.Domain.Models;

namespace {Solution}.Domain.Services;

internal sealed class {Entities}Service : I{Entities}Service
{
    public {Entity} Create(string name)
        => new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Status = {Entity}Status.Draft
        };

    public bool Activate({Entity} {entity})
    {
        if ({entity}.Status != {Entity}Status.Draft)
            return false;

        {entity}.Status = {Entity}Status.Active;

        return true;
    }
}
```

**File: `src/{Solution}.Domain/Extensions/ServiceCollectionExtensions.cs`**

```csharp
using Microsoft.Extensions.DependencyInjection;
using {Solution}.Domain.Interfaces.Services;
using {Solution}.Domain.Services;

namespace {Solution}.Domain.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterDomain(this IServiceCollection services)
    {
        services.AddScoped<I{Entities}Service, {Entities}Service>();

        return services;
    }
}
```

---

## 6. Application (required)

**Purpose:** orchestrates use cases. **References:** Domain, Common.

Rules:

- **Repository interfaces live here**, split into `I{Entity}ReadRepository` and `I{Entity}WriteRepository`. They accept and return domain models only, never EF entities or `IQueryable`.
- **Services are split** into `*QueryService` (reads, no side effects) and `*CommandService` (changes state).
- A command service follows: load through repositories → apply domain rules → persist → side effects (cache invalidation, events).
- "Not found" or "not allowed" is returned as `null` or `false`; the controller turns it into 404 or 400.
- Inputs are `sealed record` commands or query-parameter classes under `Services/{Entities}/Models`, never HTTP request models.
- Anything external (cache, broker, current user, clock, email) is an interface under `Interfaces/Services`, implemented in an outer layer. A simple in-process provider (for example a stub `CurrentUserProvider` before authentication exists) may be implemented here.

**File: `src/{Solution}.Application/{Solution}.Application.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <ProjectReference Include="..\{Solution}.Common\{Solution}.Common.csproj" />
    <ProjectReference Include="..\{Solution}.Domain\{Solution}.Domain.csproj" />
  </ItemGroup>

</Project>
```

### 6.1 Repository interfaces

**File: `src/{Solution}.Application/Interfaces/Repositories/I{Entity}ReadRepository.cs`**

```csharp
using {Solution}.Common;
using {Solution}.Domain.Models;

namespace {Solution}.Application.Interfaces.Repositories;

public interface I{Entity}ReadRepository
{
    Task<{Entity}?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<{Entity}>> Get{Entities}Async(
        string? namePart,
        OffsetPage offsetPage,
        CancellationToken cancellationToken);
}
```

**File: `src/{Solution}.Application/Interfaces/Repositories/I{Entity}WriteRepository.cs`**

```csharp
using {Solution}.Domain.Models;

namespace {Solution}.Application.Interfaces.Repositories;

public interface I{Entity}WriteRepository
{
    Task<Guid> AddAsync({Entity} {entity}, CancellationToken cancellationToken);

    /// <summary>Updates Name and Status only.</summary>
    Task<bool> UpdateAsync({Entity} {entity}, CancellationToken cancellationToken);

    /// <summary>Soft-deletes the record.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
```

### 6.2 Input models

**File: `src/{Solution}.Application/Services/{Entities}/Models/{Entities}QueryParams.cs`**

```csharp
using {Solution}.Common;

namespace {Solution}.Application.Services.{Entities}.Models;

public sealed class {Entities}QueryParams
{
    public string? NamePart { get; init; }

    public required OffsetPage OffsetPage { get; init; }
}
```

**File: `src/{Solution}.Application/Services/{Entities}/Models/Create{Entity}Command.cs`**

```csharp
namespace {Solution}.Application.Services.{Entities}.Models;

public sealed record Create{Entity}Command(string Name);
```

**File: `src/{Solution}.Application/Services/{Entities}/Models/Update{Entity}Command.cs`**

```csharp
namespace {Solution}.Application.Services.{Entities}.Models;

public sealed record Update{Entity}Command(Guid Id, string Name);
```

### 6.3 Service interfaces

**File: `src/{Solution}.Application/Interfaces/Services/Queries/I{Entity}QueryService.cs`**

```csharp
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Common;
using {Solution}.Domain.Models;

namespace {Solution}.Application.Interfaces.Services.Queries;

public interface I{Entity}QueryService
{
    Task<{Entity}?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<{Entity}>> Get{Entities}Async(
        {Entities}QueryParams queryParams,
        CancellationToken cancellationToken);
}
```

**File: `src/{Solution}.Application/Interfaces/Services/Commands/I{Entity}CommandService.cs`**

```csharp
using {Solution}.Application.Services.{Entities}.Models;

namespace {Solution}.Application.Interfaces.Services.Commands;

public interface I{Entity}CommandService
{
    Task<Guid> CreateAsync(Create{Entity}Command command, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(Update{Entity}Command command, CancellationToken cancellationToken);

    Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
```

### 6.4 Service implementations

**File: `src/{Solution}.Application/Services/{Entities}/{Entity}QueryService.cs`**

```csharp
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Application.Interfaces.Services.Queries;
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Common;
using {Solution}.Domain.Models;

namespace {Solution}.Application.Services.{Entities};

internal sealed class {Entity}QueryService : I{Entity}QueryService
{
    private readonly I{Entity}ReadRepository _readRepo;

    public {Entity}QueryService(I{Entity}ReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public Task<{Entity}?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _readRepo.GetByIdAsync(id, cancellationToken);

    public Task<PagedResult<{Entity}>> Get{Entities}Async(
        {Entities}QueryParams queryParams,
        CancellationToken cancellationToken)
        => _readRepo.Get{Entities}Async(queryParams.NamePart, queryParams.OffsetPage, cancellationToken);
}
```

**File: `src/{Solution}.Application/Services/{Entities}/{Entity}CommandService.cs`**

```csharp
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Application.Interfaces.Services.Commands;
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Domain.Interfaces.Services;

namespace {Solution}.Application.Services.{Entities};

internal sealed class {Entity}CommandService : I{Entity}CommandService
{
    private readonly I{Entity}ReadRepository _readRepo;
    private readonly I{Entity}WriteRepository _writeRepo;
    private readonly I{Entities}Service _{entities}Service;

    public {Entity}CommandService(
        I{Entity}ReadRepository readRepo,
        I{Entity}WriteRepository writeRepo,
        I{Entities}Service {entities}Service)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
        _{entities}Service = {entities}Service;
    }

    public Task<Guid> CreateAsync(Create{Entity}Command command, CancellationToken cancellationToken)
    {
        var {entity} = _{entities}Service.Create(command.Name);

        return _writeRepo.AddAsync({entity}, cancellationToken);
    }

    public async Task<bool> UpdateAsync(Update{Entity}Command command, CancellationToken cancellationToken)
    {
        var {entity} = await _readRepo.GetByIdAsync(command.Id, cancellationToken);

        if ({entity} is null)
            return false;

        {entity}.Name = command.Name;

        return await _writeRepo.UpdateAsync({entity}, cancellationToken);
    }

    public async Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var {entity} = await _readRepo.GetByIdAsync(id, cancellationToken);

        if ({entity} is null || !_{entities}Service.Activate({entity}))
            return false;

        return await _writeRepo.UpdateAsync({entity}, cancellationToken);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        => _writeRepo.DeleteAsync(id, cancellationToken);
}
```

**File: `src/{Solution}.Application/Extensions/ServiceCollectionExtensions.cs`**

```csharp
using Microsoft.Extensions.DependencyInjection;
using {Solution}.Application.Interfaces.Services.Commands;
using {Solution}.Application.Interfaces.Services.Queries;
using {Solution}.Application.Services.{Entities};

namespace {Solution}.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterApplication(this IServiceCollection services)
    {
        services.AddScoped<I{Entity}QueryService, {Entity}QueryService>();
        services.AddScoped<I{Entity}CommandService, {Entity}CommandService>();

        return services;
    }
}
```

---

## 7. DataAccess (required)

**Purpose:** persistence with EF Core and SQL Server. **References:** Application, Domain, Common.

Rules:

- Entities, configurations, mappers and repositories are `internal`. Only the DbContext, its factory and the registration extensions are `public`.
- EF entities are separate from domain models. Repositories map between them and never return entities.
- **Soft delete:** nothing is physically removed. Every query filters `!x.IsDeleted`, including filtered `Include`s. (An EF global query filter, `HasQueryFilter`, is a valid alternative; pick one approach for the whole solution.)
- **Audit fields** are set by the DbContext, never by callers.
- Read repositories use `AsNoTracking()`; use `AsSplitQuery()` when including several collections.
- Write repositories update **only specific properties** on a tracked entity, never `Update(mappedEntity)`.
- Unique indexes are filtered with `[IsDeleted] = 0`. Foreign keys use `DeleteBehavior.NoAction`. String lengths come from `DbConstants`.
- **Concurrency:** when several requests may change the same row's state (booking, stock reservation), put the guard in the write repository: update only if the current value still equals the expected one (conditional `ExecuteUpdateAsync`, a rowversion token, or a transaction with `UPDLOCK`), and return `false` otherwise. With `EnableRetryOnFailure`, explicit transactions must run inside `Database.CreateExecutionStrategy().ExecuteAsync(...)`.

**File: `src/{Solution}.DataAccess/{Solution}.DataAccess.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Riok.Mapperly" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\{Solution}.Application\{Solution}.Application.csproj" />
    <ProjectReference Include="..\{Solution}.Common\{Solution}.Common.csproj" />
    <ProjectReference Include="..\{Solution}.Domain\{Solution}.Domain.csproj" />
  </ItemGroup>

  <ItemGroup>
    <InternalsVisibleTo Include="$(AssemblyName).UnitTests" />
    <InternalsVisibleTo Include="{Solution}.WebAPI.IntegrationTests" />
    <InternalsVisibleTo Include="DynamicProxyGenAssembly2" />
  </ItemGroup>

</Project>
```

### 7.1 Constants and options

**File: `src/{Solution}.DataAccess/DbConstants.cs`**

```csharp
namespace {Solution}.DataAccess;

public static class DbConstants
{
    public const string ConnectionStringName = "{ConnectionName}";

    public const string SchemaName = "{DbSchema}";

    public const int ShortTextMaxLength = 255;
}
```

**File: `src/{Solution}.DataAccess/Configurations/DatabaseConfiguration.cs`**

```csharp
using {Solution}.Common.Configurations;

namespace {Solution}.DataAccess.Configurations;

public sealed class DatabaseConfiguration : IConfig
{
    public static string SectionName => "Database";

    public bool ApplyMigrations { get; init; }
}
```

### 7.2 Entities

**File: `src/{Solution}.DataAccess/Entities/Abstractions/DbEntityBase.cs`**

```csharp
namespace {Solution}.DataAccess.Entities.Abstractions;

internal abstract class DbEntityBase
{
    public Guid Id { get; set; }

    public bool IsDeleted { get; set; }
}
```

**File: `src/{Solution}.DataAccess/Entities/Abstractions/IAuditableEntity.cs`**

```csharp
namespace {Solution}.DataAccess.Entities.Abstractions;

internal interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; set; }

    DateTimeOffset? LastModifiedAt { get; set; }
}
```

**File: `src/{Solution}.DataAccess/Entities/Abstractions/AuditableEntityBase.cs`**

```csharp
namespace {Solution}.DataAccess.Entities.Abstractions;

internal abstract class AuditableEntityBase : DbEntityBase, IAuditableEntity
{
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastModifiedAt { get; set; }
}
```

**File: `src/{Solution}.DataAccess/Entities/{Entity}Entity.cs`**

```csharp
using {Solution}.DataAccess.Entities.Abstractions;
using {Solution}.Domain.Models;

namespace {Solution}.DataAccess.Entities;

internal sealed class {Entity}Entity : AuditableEntityBase
{
    public required string Name { get; set; }

    public {Entity}Status Status { get; set; }
}
```

### 7.3 Seed data and entity configuration

Seed data is applied through migrations, so IDs and dates must be **constant** (never `Guid.NewGuid()` or `UtcNow`).

**File: `src/{Solution}.DataAccess/SeedData/CommonSeedData.cs`**

```csharp
namespace {Solution}.DataAccess.SeedData;

internal static class CommonSeedData
{
    internal static Guid {Entity}1Id => Guid.Parse("162c2be4-42d6-8c0f-badf-019dc8c7bc0e");

    internal static DateTimeOffset CreatedAt => new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);
}
```

**File: `src/{Solution}.DataAccess/SeedData/{Entities}SeedData.cs`**

```csharp
using {Solution}.DataAccess.Entities;
using {Solution}.Domain.Models;

namespace {Solution}.DataAccess.SeedData;

internal static class {Entities}SeedData
{
    public static {Entity}Entity[] Default =>
    [
        new()
        {
            Id = CommonSeedData.{Entity}1Id,
            Name = "Sample {entity}",
            Status = {Entity}Status.Active,
            CreatedAt = CommonSeedData.CreatedAt
        }
    ];
}
```

**File: `src/{Solution}.DataAccess/EntityConfigurations/{Entity}EntityConfiguration.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using {Solution}.DataAccess.Entities;
using {Solution}.DataAccess.SeedData;

namespace {Solution}.DataAccess.EntityConfigurations;

internal sealed class {Entity}EntityConfiguration : IEntityTypeConfiguration<{Entity}Entity>
{
    public void Configure(EntityTypeBuilder<{Entity}Entity> builder)
    {
        builder.ToTable("{Entities}");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(DbConstants.ShortTextMaxLength);

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasData({Entities}SeedData.Default);
    }
}
```

For relationships:

```csharp
builder
    .HasOne(x => x.Parent)
    .WithMany(x => x.Children)
    .HasForeignKey(x => x.ParentId)
    .OnDelete(DeleteBehavior.NoAction);
```

### 7.4 DbContext

**File: `src/{Solution}.DataAccess/{Solution}DbContext.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using {Solution}.DataAccess.Entities;
using {Solution}.DataAccess.Entities.Abstractions;

namespace {Solution}.DataAccess;

public class {Solution}DbContext(DbContextOptions<{Solution}DbContext> options)
    : DbContext(options)
{
    internal virtual DbSet<{Entity}Entity> {Entities} => Set<{Entity}Entity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(DbConstants.SchemaName)
            .ApplyConfigurationsFromAssembly(typeof({Solution}DbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    private void ApplyAuditInfo()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var change in ChangeTracker.Entries())
        {
            if (change.Entity is not IAuditableEntity auditableEntity)
                continue;

            if (change.State == EntityState.Added)
                auditableEntity.CreatedAt = now;

            if (change.State == EntityState.Modified)
                auditableEntity.LastModifiedAt = now;
        }
    }
}
```

The design-time factory lets `dotnet ef` create the context without starting the API. It reads the connection string from an environment variable and falls back to a password-less local one.

**File: `src/{Solution}.DataAccess/{Solution}DbContextFactory.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;

namespace {Solution}.DataAccess;

public class {Solution}DbContextFactory : IDesignTimeDbContextFactory<{Solution}DbContext>
{
    private const string ConnectionVariable = "DB_CONNECTION_STRING";

    private const string FallbackConnection =
        "Server=localhost;Database={DbSchema};Trusted_Connection=True;TrustServerCertificate=true;";

    public {Solution}DbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionVariable) ?? FallbackConnection;

        var optionsBuilder = new DbContextOptionsBuilder<{Solution}DbContext>();

        optionsBuilder.UseSqlServer(
            connectionString,
            options => options
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DbConstants.SchemaName)
                .EnableRetryOnFailure());

        return new {Solution}DbContext(optionsBuilder.Options);
    }
}
```

### 7.5 Mapper

**File: `src/{Solution}.DataAccess/Mappers/{Entity}Mapper.cs`**

```csharp
using Riok.Mapperly.Abstractions;
using {Solution}.DataAccess.Entities;
using {Solution}.Domain.Models;

namespace {Solution}.DataAccess.Mappers;

[Mapper]
internal static partial class {Entity}Mapper
{
    [MapperIgnoreSource(nameof({Entity}Entity.IsDeleted))]
    public static partial {Entity} FromEntity({Entity}Entity entity);

    [MapperIgnoreTarget(nameof({Entity}Entity.IsDeleted))]
    public static partial {Entity}Entity ToEntity({Entity} model);
}
```

### 7.6 Repositories

**File: `src/{Solution}.DataAccess/Extensions/IQueryableExtensions.cs`**

```csharp
using {Solution}.Common;
using {Solution}.DataAccess.Entities.Abstractions;

namespace {Solution}.DataAccess.Extensions;

internal static class IQueryableExtensions
{
    /// <summary>Apply after an OrderBy, otherwise page content is not stable.</summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, OffsetPage offsetPage)
        where T : DbEntityBase
        => query
            .Skip((offsetPage.PageNumber - 1) * offsetPage.PageSize)
            .Take(offsetPage.PageSize);
}
```

**File: `src/{Solution}.DataAccess/Repositories/{Entities}/{Entity}ReadRepository.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Common;
using {Solution}.Common.Extensions;
using {Solution}.DataAccess.Entities;
using {Solution}.DataAccess.Extensions;
using {Solution}.DataAccess.Mappers;
using {Solution}.Domain.Models;

namespace {Solution}.DataAccess.Repositories.{Entities};

internal sealed class {Entity}ReadRepository : I{Entity}ReadRepository
{
    private readonly {Solution}DbContext _dbContext;

    private IQueryable<{Entity}Entity> Active{Entities}
        => _dbContext.{Entities}.Where(x => !x.IsDeleted);

    public {Entity}ReadRepository({Solution}DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<{Entity}?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await Active{Entities}
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity.MapIfNotNull({Entity}Mapper.FromEntity);
    }

    public async Task<PagedResult<{Entity}>> Get{Entities}Async(
        string? namePart,
        OffsetPage offsetPage,
        CancellationToken cancellationToken)
    {
        var query = Active{Entities}.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(namePart))
            query = query.Where(x => x.Name.Contains(namePart));

        var totalCount = await query.CountAsync(cancellationToken);

        var entities = await query
            .OrderBy(x => x.Name)
            .ApplyPaging(offsetPage)
            .ToListAsync(cancellationToken);

        return new PagedResult<{Entity}>(totalCount, offsetPage, entities.MapToList({Entity}Mapper.FromEntity));
    }
}
```

**File: `src/{Solution}.DataAccess/Repositories/{Entities}/{Entity}WriteRepository.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.DataAccess.Entities;
using {Solution}.DataAccess.Mappers;
using {Solution}.Domain.Models;

namespace {Solution}.DataAccess.Repositories.{Entities};

internal sealed class {Entity}WriteRepository : I{Entity}WriteRepository
{
    private readonly {Solution}DbContext _dbContext;

    public {Entity}WriteRepository({Solution}DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> AddAsync({Entity} {entity}, CancellationToken cancellationToken)
    {
        var entity = {Entity}Mapper.ToEntity({entity});

        entity.Id = Guid.NewGuid();

        _dbContext.{Entities}.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    public async Task<bool> UpdateAsync({Entity} {entity}, CancellationToken cancellationToken)
    {
        var entity = await FindActiveAsync({entity}.Id, cancellationToken);

        if (entity is null)
            return false;

        entity.Name = {entity}.Name;
        entity.Status = {entity}.Status;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await FindActiveAsync(id, cancellationToken);

        if (entity is null)
            return false;

        entity.IsDeleted = true;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private Task<{Entity}Entity?> FindActiveAsync(Guid id, CancellationToken cancellationToken)
        => _dbContext.{Entities}
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
```

### 7.7 Registration

**File: `src/{Solution}.DataAccess/Extensions/ServiceCollectionExtensions.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Common.Configurations.Extensions;
using {Solution}.DataAccess.Configurations;
using {Solution}.DataAccess.Repositories.{Entities};

namespace {Solution}.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.RegisterConfiguration<DatabaseConfiguration>();
        services.RegisterDbContext(configuration);
        services.AddRepositories();

        return services;
    }

    public static void RunDbInitializer(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var config = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseConfiguration>>().Value;

        if (!config.ApplyMigrations)
            return;

        scope.ServiceProvider.GetRequiredService<{Solution}DbContext>().Database.Migrate();
    }

    private static void RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DbConstants.ConnectionStringName);

        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<{Solution}DbContext>(builder => builder
                .UseSqlServer(
                    connectionString,
                    options => options
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DbConstants.SchemaName)
                        .EnableRetryOnFailure())
#if DEBUG
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors()
#endif
        );
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<I{Entity}ReadRepository, {Entity}ReadRepository>();
        services.AddScoped<I{Entity}WriteRepository, {Entity}WriteRepository>();
    }
}
```

---

## 8. WebAPI (required)

**Purpose:** HTTP surface and composition root. **References:** all other projects.

Rules:

- Controllers are thin: map request → command, call an application service, map the result → response. No business logic, no repositories, no DbContext.
- Domain models and EF entities are never exposed; use request and response records.
- Every action takes a `CancellationToken` and declares its status codes with `ProducesResponseType`.
- Result mapping: `null` → 404, `false` → 404 or 400 depending on the meaning, create → 201, update or delete → 204.
- Validate shape with data annotations; `[ApiController]` returns 400 automatically.

**File: `src/{Solution}.WebAPI/{Solution}.WebAPI.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" />
    <PackageReference Include="Riok.Mapperly" />
    <PackageReference Include="Swashbuckle.AspNetCore.SwaggerUI" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\{Solution}.Application\{Solution}.Application.csproj" />
    <ProjectReference Include="..\{Solution}.Common\{Solution}.Common.csproj" />
    <ProjectReference Include="..\{Solution}.DataAccess\{Solution}.DataAccess.csproj" />
    <ProjectReference Include="..\{Solution}.Domain\{Solution}.Domain.csproj" />
  </ItemGroup>

</Project>
```

**File: `src/{Solution}.WebAPI/Program.cs`**

```csharp
using {Solution}.Application.Extensions;
using {Solution}.DataAccess.Extensions;
using {Solution}.Domain.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.RegisterDomain();
builder.Services.RegisterDataAccess(builder.Configuration);
builder.Services.RegisterApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "{Solution} API"));
}

app.Services.RunDbInitializer();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

### 8.1 API models and mappers

**File: `src/{Solution}.WebAPI/Models/{Entities}/{Entity}Response.cs`**

```csharp
namespace {Solution}.WebAPI.Models.{Entities};

public sealed record {Entity}Response
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Status { get; set; }
}
```

**File: `src/{Solution}.WebAPI/Models/{Entities}/{Entities}SearchRequest.cs`**

```csharp
using System.ComponentModel.DataAnnotations;
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Common;

namespace {Solution}.WebAPI.Models.{Entities};

public sealed record {Entities}SearchRequest
{
    public string? NamePart { get; init; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 10;

    public {Entities}QueryParams ToQueryParams()
        => new()
        {
            NamePart = NamePart,
            OffsetPage = new OffsetPage(PageNumber, PageSize)
        };
}
```

**File: `src/{Solution}.WebAPI/Models/{Entities}/Create{Entity}Request.cs`**

```csharp
using System.ComponentModel.DataAnnotations;
using {Solution}.Application.Services.{Entities}.Models;

namespace {Solution}.WebAPI.Models.{Entities};

public sealed record Create{Entity}Request
{
    [Required]
    [StringLength(255)]
    public required string Name { get; init; }

    public Create{Entity}Command ToCommand() => new(Name);
}
```

**File: `src/{Solution}.WebAPI/Models/{Entities}/Update{Entity}Request.cs`**

```csharp
using System.ComponentModel.DataAnnotations;
using {Solution}.Application.Services.{Entities}.Models;

namespace {Solution}.WebAPI.Models.{Entities};

public sealed record Update{Entity}Request
{
    [Required]
    [StringLength(255)]
    public required string Name { get; init; }

    public Update{Entity}Command ToCommand(Guid id) => new(id, Name);
}
```

**File: `src/{Solution}.WebAPI/Models/Mappers/{Entity}ResponseMapper.cs`**

```csharp
using Riok.Mapperly.Abstractions;
using {Solution}.Domain.Models;
using {Solution}.WebAPI.Models.{Entities};

namespace {Solution}.WebAPI.Models.Mappers;

[Mapper]
public static partial class {Entity}ResponseMapper
{
    [MapperIgnoreSource(nameof({Entity}.CreatedAt))]
    [MapperIgnoreSource(nameof({Entity}.LastModifiedAt))]
    public static partial {Entity}Response ToResponse({Entity} model);
}
```

### 8.2 Controller

**File: `src/{Solution}.WebAPI/Controllers/{Entities}Controller.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using {Solution}.Application.Interfaces.Services.Commands;
using {Solution}.Application.Interfaces.Services.Queries;
using {Solution}.Common;
using {Solution}.Common.Extensions;
using {Solution}.WebAPI.Models.{Entities};
using {Solution}.WebAPI.Models.Mappers;

namespace {Solution}.WebAPI.Controllers;

[Route("{entities}")]
[ApiController]
public sealed class {Entities}Controller : ControllerBase
{
    private const string GetByIdRoute = "Get{Entity}ById";

    private readonly I{Entity}QueryService _queryService;
    private readonly I{Entity}CommandService _commandService;

    public {Entities}Controller(
        I{Entity}QueryService queryService,
        I{Entity}CommandService commandService)
    {
        _queryService = queryService;
        _commandService = commandService;
    }

    [HttpGet]
    [ProducesResponseType<PagedResult<{Entity}Response>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get{Entities}Async(
        [FromQuery] {Entities}SearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _queryService.Get{Entities}Async(request.ToQueryParams(), cancellationToken);

        var items = result.Items.MapToArray({Entity}ResponseMapper.ToResponse);

        return Ok(new PagedResult<{Entity}Response>(result.TotalCount, result.OffsetPage, items));
    }

    [HttpGet("{id:guid}", Name = GetByIdRoute)]
    [ProducesResponseType<{Entity}Response>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var {entity} = await _queryService.GetByIdAsync(id, cancellationToken);

        return {entity} is null
            ? NotFound()
            : Ok({Entity}ResponseMapper.ToResponse({entity}));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] Create{Entity}Request request,
        CancellationToken cancellationToken)
    {
        var id = await _commandService.CreateAsync(request.ToCommand(), cancellationToken);

        return CreatedAtRoute(GetByIdRoute, new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] Update{Entity}Request request,
        CancellationToken cancellationToken)
    {
        var updated = await _commandService.UpdateAsync(request.ToCommand(id), cancellationToken);

        return updated ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var activated = await _commandService.ActivateAsync(id, cancellationToken);

        return activated ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _commandService.DeleteAsync(id, cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
```

### 8.3 Settings

Keep real secrets out of committed files: use `dotnet user-secrets` locally and environment variables (`ConnectionStrings__{ConnectionName}`) elsewhere.

**File: `src/{Solution}.WebAPI/appsettings.json`**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "{ConnectionName}": ""
  },
  "Database": {
    "ApplyMigrations": false
  }
}
```

**File: `src/{Solution}.WebAPI/appsettings.Development.json`**

```json
{
  "ConnectionStrings": {
    "{ConnectionName}": "Server=localhost;Database={DbSchema};Trusted_Connection=True;TrustServerCertificate=true;"
  },
  "Database": {
    "ApplyMigrations": true
  }
}
```

For SQL Server with a login (for example in a container) use `Server=127.0.0.1,1433;Database={DbSchema};User Id=SA;Password=<your-password>;TrustServerCertificate=true;`.

**File: `src/{Solution}.WebAPI/Properties/launchSettings.json`**

```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "https": {
      "commandName": "Project",
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

Run with `dotnet run --project src/{Solution}.WebAPI`; Swagger UI is at `/swagger`.

---

## 9. Migrations

Requirements (already covered above): `Microsoft.EntityFrameworkCore.Design` in DataAccess and the design-time factory. Install the CLI tool as a local tool so the version is committed with the repository:

```bash
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 10.0.16
```

Run from the solution root. DataAccess is both the target and the startup project:

```bash
# create the first migration (no database needed)
dotnet ef migrations add Initial --project src/{Solution}.DataAccess --startup-project src/{Solution}.DataAccess

# apply to a database (set DB_CONNECTION_STRING first if the fallback does not fit)
dotnet ef database update --project src/{Solution}.DataAccess --startup-project src/{Solution}.DataAccess

# undo the last, not yet applied, migration
dotnet ef migrations remove --project src/{Solution}.DataAccess --startup-project src/{Solution}.DataAccess
```

- Commit the generated `Migrations/` folder. Name migrations after the change (`AddedOrderEntities`).
- With `Database:ApplyMigrations = true` the API applies pending migrations at startup. Use it for development; in production prefer a deployment step (`dotnet ef migrations script --idempotent`).
- **Create the `Initial` migration before running the API or the integration tests**, otherwise no database is created.
- "Unable to create a DbContext": check the factory and that the solution builds.
- "Model has pending changes" on startup: add a new migration.

---

## 10. Testing (recommended)

| Project | What it tests | Needs |
|---|---|---|
| `WebAPI.UnitTests` | controller status codes and mapping, services mocked | nothing |
| `DataAccess.UnitTests` | repositories on EF InMemory | nothing |
| `WebAPI.IntegrationTests` | real HTTP pipeline and SQL Server | Docker or Podman |

Structure each test as Arrange / Act / Assert. Add `Domain.UnitTests` and `Application.UnitTests` the same way once those layers hold real logic (Application tests need `InternalsVisibleTo` in the Application project).

### 10.1 Controller tests

**File: `tests/{Solution}.WebAPI.UnitTests/{Solution}.WebAPI.UnitTests.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="Moq" />
    <PackageReference Include="xunit" />
    <PackageReference Include="xunit.runner.visualstudio" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\{Solution}.WebAPI\{Solution}.WebAPI.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

**File: `tests/{Solution}.WebAPI.UnitTests/Controllers/{Entities}ControllerTests.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using Moq;
using {Solution}.Application.Interfaces.Services.Commands;
using {Solution}.Application.Interfaces.Services.Queries;
using {Solution}.Domain.Models;
using {Solution}.WebAPI.Controllers;
using {Solution}.WebAPI.Models.{Entities};

namespace {Solution}.WebAPI.UnitTests.Controllers;

public sealed class {Entities}ControllerTests
{
    private readonly Mock<I{Entity}QueryService> _queryServiceMock = new();
    private readonly Mock<I{Entity}CommandService> _commandServiceMock = new();
    private readonly {Entities}Controller _controller;

    public {Entities}ControllerTests()
    {
        _controller = new {Entities}Controller(_queryServiceMock.Object, _commandServiceMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_NullServiceResponse_ReturnsStatus404()
    {
        // Arrange
        var id = Guid.NewGuid();

        _queryServiceMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(({Entity}?)null);

        // Act
        var result = await _controller.GetByIdAsync(id, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetByIdAsync_EntityExists_ReturnsResponse()
    {
        // Arrange
        var model = new {Entity} { Id = Guid.NewGuid(), Name = "Test", Status = {Entity}Status.Active };

        _queryServiceMock
            .Setup(x => x.GetByIdAsync(model.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(model);

        // Act
        var result = await _controller.GetByIdAsync(model.Id, CancellationToken.None);

        // Assert
        var response = Assert.IsType<{Entity}Response>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(model.Name, response.Name);
    }
}
```

### 10.2 Repository tests

InMemory ignores transactions, raw SQL, unique indexes and foreign keys. Cover code that depends on them with integration tests.

**File: `tests/{Solution}.DataAccess.UnitTests/{Solution}.DataAccess.UnitTests.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="Moq" />
    <PackageReference Include="xunit" />
    <PackageReference Include="xunit.runner.visualstudio" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\{Solution}.DataAccess\{Solution}.DataAccess.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

**File: `tests/{Solution}.DataAccess.UnitTests/TestDbContextFactory.cs`**

```csharp
using Microsoft.EntityFrameworkCore;

namespace {Solution}.DataAccess.UnitTests;

internal static class TestDbContextFactory
{
    public static {Solution}DbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<{Solution}DbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new {Solution}DbContext(options);
    }
}
```

**File: `tests/{Solution}.DataAccess.UnitTests/Repositories/{Entity}ReadRepositoryTests.cs`**

```csharp
using {Solution}.DataAccess.Entities;
using {Solution}.DataAccess.Repositories.{Entities};

namespace {Solution}.DataAccess.UnitTests.Repositories;

public sealed class {Entity}ReadRepositoryTests : IDisposable
{
    private readonly {Solution}DbContext _dbContext;
    private readonly {Entity}ReadRepository _repository;

    public {Entity}ReadRepositoryTests()
    {
        _dbContext = TestDbContextFactory.CreateInMemoryContext();
        _repository = new {Entity}ReadRepository(_dbContext);
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task GetByIdAsync_EntityDoesNotExist_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_EntityIsSoftDeleted_ReturnsNull()
    {
        // Arrange
        var entity = new {Entity}Entity { Id = Guid.NewGuid(), Name = "Test", IsDeleted = true };

        _dbContext.{Entities}.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(entity.Id, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}
```

### 10.3 Integration tests

The fixture starts SQL Server in a container, points the API at it and lets the API apply migrations. The API runs under the `IntegrationTests` environment.

**File: `src/{Solution}.WebAPI/appsettings.IntegrationTests.json`**

```json
{
  "Database": {
    "ApplyMigrations": true
  }
}
```

**File: `tests/{Solution}.WebAPI.IntegrationTests/{Solution}.WebAPI.IntegrationTests.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Alba" />
    <PackageReference Include="coverlet.collector" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="Moq" />
    <PackageReference Include="Testcontainers.MsSql" />
    <PackageReference Include="xunit" />
    <PackageReference Include="xunit.runner.visualstudio" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\{Solution}.DataAccess\{Solution}.DataAccess.csproj" />
    <ProjectReference Include="..\..\src\{Solution}.WebAPI\{Solution}.WebAPI.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

**File: `tests/{Solution}.WebAPI.IntegrationTests/WebAppFixture.cs`**

```csharp
using Alba;
using Microsoft.AspNetCore.Hosting;
using Testcontainers.MsSql;

namespace {Solution}.WebAPI.IntegrationTests;

public sealed class WebAppFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public IAlbaHost Host { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _sqlServer.StartAsync();

        Host = await AlbaHost.For<Program>(builder =>
        {
            builder.UseEnvironment("IntegrationTests");
            builder.UseSetting("ConnectionStrings:{ConnectionName}", _sqlServer.GetConnectionString());

            // Replace external services with test doubles here:
            // builder.ConfigureServices(services => services.AddScoped(_ => mock.Object));
        });
    }

    public async Task DisposeAsync()
    {
        await Host.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }
}
```

**File: `tests/{Solution}.WebAPI.IntegrationTests/{Entities}Tests.cs`**

```csharp
using System.Net;
using {Solution}.Common;
using {Solution}.WebAPI.Models.{Entities};

namespace {Solution}.WebAPI.IntegrationTests;

public sealed class {Entities}Tests : IClassFixture<WebAppFixture>
{
    private readonly WebAppFixture _fixture;

    public {Entities}Tests(WebAppFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Get{Entities}_SeededDatabase_ReturnsItems()
    {
        var response = await _fixture.Host.Scenario(scenario =>
        {
            scenario.Get.Url("/{entities}");
            scenario.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        var page = response.ReadAsJson<PagedResult<{Entity}Response>>();

        Assert.NotNull(page);
        Assert.NotEmpty(page.Items);
    }
}
```

### 10.4 Commands

```bash
dotnet test {Solution}.slnx                                   # everything (needs Docker)
dotnet test tests/{Solution}.WebAPI.UnitTests                 # one project
dotnet test tests/{Solution}.DataAccess.UnitTests --filter "FullyQualifiedName~{Entity}ReadRepositoryTests"
```

---

## 11. Infrastructure (optional)

Add this project only when the solution talks to something external besides its database. The required skeleton compiles and runs without it. It contains two independent modules: **11.2 cache** and **11.3 messaging**. Take either or both.

**Without Infrastructure**, do not create `ICacheService`, `INotificationService`, `CacheKeyHelper`, event types or the infrastructure packages.

### 11.1 Project setup

1. Add to `{Solution}.slnx`: `<Project Path="src/{Solution}.Infrastructure/{Solution}.Infrastructure.csproj" />`
2. Add to the WebAPI csproj: `<ProjectReference Include="..\{Solution}.Infrastructure\{Solution}.Infrastructure.csproj" />`
3. In `Program.cs` add `using {Solution}.Infrastructure.Extensions;` and, before `RegisterApplication()`, the line `builder.Services.RegisterInfrastructure(builder.Configuration);`

The files below include both modules. To take only one, delete the other module's package references, files and lines in `RegisterInfrastructure`.

**File (infrastructure): `src/{Solution}.Infrastructure/{Solution}.Infrastructure.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <PackageReference Include="Azure.Messaging.ServiceBus" />
    <PackageReference Include="Microsoft.Extensions.Caching.Hybrid" />
    <PackageReference Include="Microsoft.Extensions.Caching.Postgres" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\{Solution}.Application\{Solution}.Application.csproj" />
    <ProjectReference Include="..\{Solution}.Common\{Solution}.Common.csproj" />
  </ItemGroup>

</Project>
```

**File (infrastructure): `src/{Solution}.Infrastructure/Extensions/ServiceCollectionExtensions.cs`**

```csharp
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using {Solution}.Application.Interfaces.Services;
using {Solution}.Common.Configurations;
using {Solution}.Common.Configurations.Extensions;
using {Solution}.Infrastructure.Cache;
using {Solution}.Infrastructure.Notifications;

namespace {Solution}.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    private const string PostgresCacheSection = "PostgresCache";

    public static IServiceCollection RegisterInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCache(configuration);
        services.AddMessaging();

        return services;
    }

    private static void AddCache(this IServiceCollection services, IConfiguration configuration)
    {
        // The distributed (L2) cache is optional; HybridCache works in memory without it.
        if (!configuration.GetValue<bool>($"{PostgresCacheSection}:Disabled"))
        {
            services.AddDistributedPostgresCache(options =>
            {
                configuration.GetSection(PostgresCacheSection).Bind(options);
                options.ConnectionString = configuration.GetConnectionString(PostgresCacheSection);
            });
        }

        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(
                    configuration.GetValue("HybridCache:ExpirationMinutes", 5)),
                LocalCacheExpiration = TimeSpan.FromMinutes(
                    configuration.GetValue("HybridCache:LocalExpirationMinutes", 5))
            };
        });

        services.AddScoped<ICacheService, CacheService>();
    }

    private static void AddMessaging(this IServiceCollection services)
    {
        services.RegisterConfiguration<ServiceBusConfiguration>();

        services.AddSingleton(provider =>
        {
            var config = provider.GetRequiredService<IOptions<ServiceBusConfiguration>>().Value;

            return new ServiceBusClient(config.ConnectionString);
        });

        services.AddScoped<INotificationService, NotificationService>();
    }
}
```

### 11.2 Cache module

`HybridCache` gives a memory (L1) cache plus an optional distributed (L2) cache, here PostgreSQL. Rules:

- Application sees only `ICacheService`.
- **Build cache keys in one place**, `CacheKeyHelper`.
- Every command that changes cached data removes the affected keys or tags.

**File (infrastructure): `src/{Solution}.Application/Interfaces/Services/ICacheService.cs`**

```csharp
namespace {Solution}.Application.Interfaces.Services;

public interface ICacheService
{
    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    Task RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
}
```

**File (infrastructure): `src/{Solution}.Application/Services/CacheKeyHelper.cs`**

```csharp
using {Solution}.Application.Services.{Entities}.Models;

namespace {Solution}.Application.Services;

internal static class CacheKeyHelper
{
    public const string {Entities}ListTag = "{Entities}List";

    public static string Get{Entity}Key(Guid id) => $"{Entity}_{id}";

    public static string Get{Entities}PageKey({Entities}QueryParams queryParams) =>
        $"{Entities}_{queryParams.NamePart}_{queryParams.OffsetPage.PageNumber}_{queryParams.OffsetPage.PageSize}";
}
```

**File (infrastructure): `src/{Solution}.Infrastructure/Cache/CacheService.cs`**

```csharp
using Microsoft.Extensions.Caching.Hybrid;
using {Solution}.Application.Interfaces.Services;

namespace {Solution}.Infrastructure.Cache;

internal sealed class CacheService : ICacheService
{
    private const string CacheKeyPrefix = "{Solution}";

    private readonly HybridCache _hybridCache;

    public CacheService(HybridCache hybridCache)
    {
        _hybridCache = hybridCache;
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            GetCacheKey(key),
            factory,
            tags: tags,
            cancellationToken: cancellationToken);

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        => await _hybridCache.RemoveAsync(GetCacheKey(key), cancellationToken);

    public async Task RemoveByTagAsync(string tag, CancellationToken cancellationToken = default)
        => await _hybridCache.RemoveByTagAsync(tag, cancellationToken);

    private static string GetCacheKey(string key) => $"{CacheKeyPrefix}_{key}";
}
```

Services using the cache replace the required versions from section 6.4.

**File (infrastructure): `src/{Solution}.Application/Services/{Entities}/{Entity}QueryService.cs`**

```csharp
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Application.Interfaces.Services;
using {Solution}.Application.Interfaces.Services.Queries;
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Common;
using {Solution}.Domain.Models;

namespace {Solution}.Application.Services.{Entities};

internal sealed class {Entity}QueryService : I{Entity}QueryService
{
    private readonly I{Entity}ReadRepository _readRepo;
    private readonly ICacheService _cacheService;

    public {Entity}QueryService(I{Entity}ReadRepository readRepo, ICacheService cacheService)
    {
        _readRepo = readRepo;
        _cacheService = cacheService;
    }

    public Task<{Entity}?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _cacheService.GetOrCreateAsync(
            CacheKeyHelper.Get{Entity}Key(id),
            async token => await _readRepo.GetByIdAsync(id, token),
            cancellationToken: cancellationToken);

    public Task<PagedResult<{Entity}>> Get{Entities}Async(
        {Entities}QueryParams queryParams,
        CancellationToken cancellationToken)
        => _cacheService.GetOrCreateAsync(
            CacheKeyHelper.Get{Entities}PageKey(queryParams),
            async token => await _readRepo.Get{Entities}Async(queryParams.NamePart, queryParams.OffsetPage, token),
            tags: [CacheKeyHelper.{Entities}ListTag],
            cancellationToken: cancellationToken);
}
```

**File (infrastructure): `src/{Solution}.Application/Services/{Entities}/{Entity}CommandService.cs`**

```csharp
using {Solution}.Application.Interfaces.Repositories;
using {Solution}.Application.Interfaces.Services;
using {Solution}.Application.Interfaces.Services.Commands;
using {Solution}.Application.Services.{Entities}.Models;
using {Solution}.Domain.Interfaces.Services;

namespace {Solution}.Application.Services.{Entities};

internal sealed class {Entity}CommandService : I{Entity}CommandService
{
    private readonly I{Entity}ReadRepository _readRepo;
    private readonly I{Entity}WriteRepository _writeRepo;
    private readonly I{Entities}Service _{entities}Service;
    private readonly ICacheService _cacheService;

    public {Entity}CommandService(
        I{Entity}ReadRepository readRepo,
        I{Entity}WriteRepository writeRepo,
        I{Entities}Service {entities}Service,
        ICacheService cacheService)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
        _{entities}Service = {entities}Service;
        _cacheService = cacheService;
    }

    public async Task<Guid> CreateAsync(Create{Entity}Command command, CancellationToken cancellationToken)
    {
        var {entity} = _{entities}Service.Create(command.Name);

        var id = await _writeRepo.AddAsync({entity}, cancellationToken);

        await InvalidateAsync(id, cancellationToken);

        return id;
    }

    public async Task<bool> UpdateAsync(Update{Entity}Command command, CancellationToken cancellationToken)
    {
        var {entity} = await _readRepo.GetByIdAsync(command.Id, cancellationToken);

        if ({entity} is null)
            return false;

        {entity}.Name = command.Name;

        var updated = await _writeRepo.UpdateAsync({entity}, cancellationToken);

        if (updated)
            await InvalidateAsync(command.Id, cancellationToken);

        return updated;
    }

    public async Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var {entity} = await _readRepo.GetByIdAsync(id, cancellationToken);

        if ({entity} is null || !_{entities}Service.Activate({entity}))
            return false;

        var updated = await _writeRepo.UpdateAsync({entity}, cancellationToken);

        if (updated)
            await InvalidateAsync(id, cancellationToken);

        return updated;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _writeRepo.DeleteAsync(id, cancellationToken);

        if (deleted)
            await InvalidateAsync(id, cancellationToken);

        return deleted;
    }

    private async Task InvalidateAsync(Guid id, CancellationToken cancellationToken)
    {
        await _cacheService.RemoveAsync(CacheKeyHelper.Get{Entity}Key(id), cancellationToken);
        await _cacheService.RemoveByTagAsync(CacheKeyHelper.{Entities}ListTag, cancellationToken);
    }
}
```

`RemoveByTagAsync` receives the tag as is, so tags are not prefixed.

Settings (merge into `appsettings.Development.json`; set `"Disabled": true` to skip PostgreSQL):

```json
{
  "ConnectionStrings": {
    "PostgresCache": "Host=127.0.0.1;Port=5433;Username=postgres;Password=<your-password>;Database=app-cache;"
  },
  "PostgresCache": {
    "Disabled": false,
    "SchemaName": "public",
    "TableName": "cache",
    "CreateIfNotExists": true
  },
  "HybridCache": {
    "ExpirationMinutes": 5,
    "LocalExpirationMinutes": 5
  }
}
```

### 11.3 Messaging module

Publishes integration events to an Azure Service Bus topic. Consumers belong in a **separate solution**; share only the event contracts with them.

**File (infrastructure): `src/{Solution}.Common/Configurations/ServiceBusConfiguration.cs`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace {Solution}.Common.Configurations;

public sealed class ServiceBusConfiguration : IConfig
{
    public static string SectionName => "ServiceBus";

    [Required]
    public required string ConnectionString { get; init; }

    [Required]
    public required string TopicName { get; init; }
}
```

**File (infrastructure): `src/{Solution}.Common/Events/BaseEvent.cs`**

```csharp
namespace {Solution}.Common.Events;

public abstract record BaseEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public abstract string EventType { get; }
}
```

**File (infrastructure): `src/{Solution}.Common/Events/{Entity}ActivatedEvent.cs`**

```csharp
namespace {Solution}.Common.Events;

public sealed record {Entity}ActivatedEvent : BaseEvent
{
    public override string EventType => nameof({Entity}ActivatedEvent);

    public Guid {Entity}Id { get; init; }
}
```

**File (infrastructure): `src/{Solution}.Application/Interfaces/Services/INotificationService.cs`**

```csharp
using {Solution}.Common.Events;

namespace {Solution}.Application.Interfaces.Services;

public interface INotificationService
{
    Task PublishEventAsync<T>(T @event, CancellationToken cancellationToken)
        where T : BaseEvent;
}
```

**File (infrastructure): `src/{Solution}.Infrastructure/Notifications/NotificationService.cs`**

```csharp
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using {Solution}.Application.Interfaces.Services;
using {Solution}.Common.Configurations;
using {Solution}.Common.Events;

namespace {Solution}.Infrastructure.Notifications;

internal sealed class NotificationService : INotificationService
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusConfiguration _config;

    public NotificationService(ServiceBusClient client, IOptions<ServiceBusConfiguration> config)
    {
        _client = client;
        _config = config.Value;
    }

    public async Task PublishEventAsync<T>(T @event, CancellationToken cancellationToken)
        where T : BaseEvent
    {
        var message = new ServiceBusMessage(JsonSerializer.Serialize(@event))
        {
            MessageId = @event.EventId.ToString(),
            Subject = @event.EventType,
            ApplicationProperties = { ["eventtype"] = @event.EventType }
        };

        await using var sender = _client.CreateSender(_config.TopicName);

        await sender.SendMessageAsync(message, cancellationToken);
    }
}
```

Publish from a command service **after** the change is saved:

```csharp
await _notificationService.PublishEventAsync(
    new {Entity}ActivatedEvent { {Entity}Id = id },
    cancellationToken);
```

Settings (real connection string goes to user secrets):

```json
{
  "ServiceBus": {
    "ConnectionString": "",
    "TopicName": "{entity}-events"
  }
}
```

The connection string is validated on start, so set it wherever this module is enabled. For integration tests add dummy values to `appsettings.IntegrationTests.json` (and `"PostgresCache": { "Disabled": true }`), and replace `INotificationService` with a mock in the fixture.

---

## 12. Containerization (optional)

Skip this section if the project does not need containers. Nothing in the required skeleton depends on it; only the integration tests use a container runtime.

The Dockerfile is built from the solution root: `docker build -f src/{Solution}.WebAPI/Dockerfile -t {entity}-api .`

**File (docker): `src/{Solution}.WebAPI/Dockerfile`**

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY Directory.Build.props Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/{Solution}.WebAPI/{Solution}.WebAPI.csproj -c Release -o /app/publish

FROM base AS final
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "{Solution}.WebAPI.dll"]
```

**File (docker): `.dockerignore`**

```
**/.git
**/.vs
**/.vscode
**/bin
**/obj
**/*.user
**/.env
**/Dockerfile*
**/docker-compose*
```

Local dependencies only (the API itself runs from the IDE). Set `MSSQL_SA_PASSWORD` and `POSTGRES_PASSWORD` in an untracked `.env` file, then run `docker compose up -d`. Remove the `postgres` service if the distributed cache is not used.

**File (docker): `docker-compose.yml`**

```yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: ${MSSQL_SA_PASSWORD}
    ports:
      - "1433:1433"

  postgres:
    image: postgres:17
    environment:
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
      POSTGRES_DB: app-cache
    ports:
      - "5433:5432"
```

**Without containers:** use LocalDB or an installed SQL Server, set `PostgresCache:Disabled` to `true`, and leave the integration tests out of the solution or filter them out of CI.

---

## 13. Central package management

**Default approach.** `ManagePackageVersionsCentrally` is on, so:

- `Directory.Packages.props` holds every version as `<PackageVersion Include="X" Version="1.0.0" />`.
- Project files use `<PackageReference Include="X" />` **without** `Version`; specifying one is an error (`NU1008`).
- `CentralPackageTransitivePinningEnabled` also applies the central version to transitive dependencies. If restore reports `NU1109` (downgrade), raise the central version of that package.
- A single project may deviate with `VersionOverride="2.0.0"`; use it rarely.

Adding a package: add the `PackageVersion` line, then the `PackageReference` in the project (`dotnet add <project> package X` does both).

`dotnet new` templates such as `webapi` may write versions into project files. Move them to `Directory.Packages.props`.

**Alternatives**

| Approach | How | When |
|---|---|---|
| Per-project versions | Remove both properties and `Directory.Packages.props`; put `Version` on each `PackageReference`. | Very small solutions. |
| MSBuild version properties | Define `<EfVersion>10.0.16</EfVersion>` in `Directory.Build.props`, use `Version="$(EfVersion)"`. | Shared versions without CPM. |

With per-project versions, copy the versions from section 3.1 into each project file.

---

## 14. Object mapping

**Default approach: Mapperly** (`Riok.Mapperly`), a source generator: no reflection, mistakes surface at compile time.

- A mapper is a `[Mapper] static partial class` with `static partial` methods.
- `[MapperIgnoreSource]` / `[MapperIgnoreTarget]` exclude members such as `IsDeleted`.
- `[MapProperty(source, target)]` renames; with `Use = nameof(Method)` it applies a custom conversion.
- To delegate nested objects to another mapper:

```csharp
[UserMapping(Default = true)]
private static Child MapChild(ChildEntity entity) => ChildMapper.FromEntity(entity);
```

- Treat Mapperly warnings (`RMG…`) as defects.

**Whatever tool is used, keep these rules:** mapping happens at layer boundaries (entity ↔ domain in DataAccess, domain → response in WebAPI); persistence fields such as `IsDeleted` never leave DataAccess; mappers contain no business logic.

**Alternatives**

| Option | Notes |
|---|---|
| Hand-written extension methods | No dependency, fully explicit, more code to maintain. |
| Mapster | Runtime or generated mapping with little configuration. |
| AutoMapper | Mature, convention based, errors appear at runtime; recent versions require a commercial license for many users, so check before adopting. |

Hand-written equivalent of the sample entity mapper:

```csharp
internal static class {Entity}Mapper
{
    public static {Entity} FromEntity({Entity}Entity entity)
        => new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            LastModifiedAt = entity.LastModifiedAt
        };

    public static {Entity}Entity ToEntity({Entity} model)
        => new()
        {
            Id = model.Id,
            Name = model.Name,
            Status = model.Status,
            CreatedAt = model.CreatedAt,
            LastModifiedAt = model.LastModifiedAt
        };
}
```

---

## 15. Checklists

### 15.1 New skeleton

1. Create the root files (section 3) and `.gitignore`.
2. Create Common, Domain, Application, DataAccess, WebAPI (sections 4–8).
3. Create the test projects (section 10).
4. `dotnet build {Solution}.slnx`
5. Install `dotnet-ef` and add the `Initial` migration (section 9).
6. `dotnet test` for both unit test projects, then the integration tests if Docker is available.
7. `dotnet run --project src/{Solution}.WebAPI` and open `/swagger`.
8. Add optional parts (sections 11, 12) only if needed.

### 15.2 Adding an entity

1. Domain: model (and enum); domain service only if there are rules.
2. Application: `I{Entity}ReadRepository`, `I{Entity}WriteRepository`.
3. DataAccess: entity, configuration, DbSet, mapper, read and write repositories, register them.
4. DataAccess: seed data if needed, then `dotnet ef migrations add Added{Entity}`.
5. Application: input models, query and command service interfaces and implementations, register them.
6. WebAPI: request and response models, mapper, controller.
7. Tests: repository tests, controller tests, an integration scenario for the main flow.
