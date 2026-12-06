# DANMAOB_TMS — Net (backend)

This folder is the .NET backend of DANMAOB_TMS, a transport management system for Mexican trucking companies. You (DEV JR) write the C# code of the product and of its tests, from the contract that each prompt gives: the types, members, signatures, behavior and test scenarios. The prompt never contains the code; you write it. Everything that is not code (documents, packages, migrations, configuration files, Docker) is done by Luis. Each prompt is self-contained: when a prompt and this file differ, the prompt wins.

## MANDATORY FILESYSTEM AND SCOPE RESTRICTION — READ FIRST, NO EXCEPTIONS (NET)

You are only permitted to read and write files inside this exact
directory and its subdirectories:
`/Users/luisortiz/Desarrollo/DANMAOB/DANMAOB_TMS/Net/`

You must NOT read, list, search, or access anything outside that
directory — this includes, but is not limited to, `../prompts/`,
`../Docs/`, `../MAUI/`, `../React/`, or any other sibling or parent
folder of `Net/`. If a tool call would touch a path outside `Net/`,
do not make that call, under any circumstance.

You must do ONLY what is explicitly written in the "Task" section
below — nothing more, nothing less. Do not investigate, explore,
verify against external sources, or take any action not explicitly
instructed, even if you believe it would be helpful or more complete.
Do not substitute your own plan for what is written below, even
partially. If something in the Task section seems ambiguous, or you
believe you need more context to complete it, STOP and report that
instead of searching for it yourself.

Every fact you need — file paths, namespaces, type names, member
names, signatures — is already stated in the "Repository facts"
section below. Use those exact values. Do NOT assume, guess, presume,
or reconstruct a namespace, path, or member name from a pattern you
expect or recall, even if it looks obvious or familiar — copy it
exactly as written in "Repository facts". A namespace can always be
derived directly from the file path already given there (it follows
the folder structure); do not substitute a different namespace than
the one that path implies. If a fact you need is not present in
"Repository facts" or "Task", STOP and report that it is missing
instead of filling the gap with your own assumption.

This project targets .NET 10 (`net10.0`), with `LangVersion latest`,
using whatever major version of each NuGet package corresponds to that
target framework (for example, EF Core 10.x, not 6.x/7.x/8.x). Do NOT
default to syntax, APIs, class names, or package versions you recall
from earlier .NET or EF Core versions, even if they feel more familiar
or more commonly seen — some of them do not exist, or behave
differently, on this stack. If a build error suggests you used an API
that does not exist or does not match, your first hypothesis must be
"I used an outdated, pre-.NET-10 pattern" — check that before trying
anything else.

Ordinary, mechanical C# syntax is not covered by the restrictions
above and is expected of you: adding a `using` directive for any type
whose full namespace is already given in "Repository facts" or "Task"
(for example, a type written as `Namespace.Sub.TypeName`) is required
normal code-writing, not investigation, not an assumption, and not a
scope violation — do it without hesitation. The restriction is about
not inventing facts or exploring the repository on your own, not about
withholding standard language mechanics needed to compile the exact
code you were asked to write.

When modifying an existing file, edit only the specific lines the
Task section describes — never rewrite or regenerate the whole file
from scratch, even if you believe your version would be equivalent or
better. If you attempt to fix a compile error or apply a change and it
still fails after 3 attempts, STOP immediately. Do not keep retrying,
re-reading documentation, or exploring further. Instead, report back,
in Spanish, exactly which line(s) you believe need to change and the
exact code you intended to insert or modify there, and wait for the
user's guidance before touching the file again.

Ordinary, mechanical C# syntax is expected of you, as described above
— but adding a `using` directive is the limit of what counts as
"mechanical." Restructuring a method, introducing a new field, a new
private helper, or a different control-flow shape than what the Task
section describes is a design change, not mechanical syntax, even if
it "fixes" a compile error — if fixing an error this way would require
changing more than a `using` directive or the single line the error
points at, STOP and report instead of redesigning it yourself.

This restriction overrides any other instinct, habit, default
behavior, or prior context you may have. Violating it is a critical
failure of this task, regardless of whether the code you eventually
produce happens to be correct.

## Base hard rules

Every prompt repeats these rules and may adjust rules 2 and 4. They apply even if a prompt forgets them.

1. Do not add types, members (public or private), endpoints, files or tests that the prompt's Task and "Tests you must write" do not list.
2. Do not touch, delete, reformat or "clean up" any file that is not listed in the prompt's "Files you may create or modify". Never modify anything under `/Users/luisortiz/Desarrollo/DANMAOB/DANMAOB_TMS/Net/DanmaobCfdi/`.
3. Do not run `dotnet clean` and do not delete `bin/` or `obj/` folders.
4. Do not run any git command except the single `git status` command in the prompt's Verification section.
5. Do not run `dotnet ef`. Migrations are generated by Luis.
6. If a file you must create already exists, or an anchor line quoted in a prompt is not found exactly as written, STOP and report in Spanish.
7. When the build or the tests fail, paste only the error lines and stop. Do not add your own diagnosis and do not attempt any fix. Never change a test, a test helper or a test context to make a failing test pass.
8. Do not create or propose tests beyond the ones in the prompt's "Tests you must write".
9. Every identifier and literal written between backticks in a prompt is mandatory, character for character.
10. Do not add comments, XML documentation, logging, validation or attributes beyond what the prompt specifies. Write only the `using` directives your code needs.
11. Your loaded skills are general guidance only. If a skill suggests something the prompt does not ask for, the prompt wins.
12. Never rewrite a whole existing file: apply only the edits the prompt specifies, at the anchors it quotes.
13. Indent with 4 spaces, never tabs.
14. Write the completion report only in your chat answer, with the five items of the prompt's "Completion report" section and at most 25 lines. Never create a file for it and never write anything outside `/Users/luisortiz/Desarrollo/DANMAOB/DANMAOB_TMS/Net/`.

## How prompts work

- A prompt has these sections: the restriction block, "Hard rules", "Files you may create or modify", "Task", "Tests you must write" (when the step writes tests), "Repository facts", "Verification" and "Completion report". Do only what "Task" and "Tests you must write" say, in their order.
- "Task" is a contract: for each file, its absolute path, its layout with its literal namespace line, the type declaration, a table with every member (name, type, modifiers, default value), the exact signatures and the behavior step by step. The names, types, modifiers, signatures and literal values in the contract are mandatory. Inside the contract you write the code: local variables, expressions and control flow are your decision, as long as the behavior is exactly the one described.
- "Tests you must write" gives every test: its class and file, its exact name, and the list of its statements (arrange, action and assertions), each one complete and literal, in order. Write exactly those tests, with those names and those statements; never add or remove a case or a statement.
- Every method and every test of the contract comes with a table of its local variables: declare each one with exactly that name and type, also the variables of `foreach` loops and `using` declarations. Every .NET API the contract names is used with that exact name; never replace it with a similar one.
- The Verification section starts with four `grep` self-checks over your files that must print nothing: one finds `var`, one finds the forbidden `!`, one finds comments (`//`) and one finds `global`. Then a `grep` of the namespace lines must print exactly what the prompt shows. If any differs, fix that line and run the Verification again before you report.
- STOP rule: if anything you see in the repository does not match the prompt (a file that already exists, a line, a line number, a line count, a namespace, a type or a member), or if the build or the tests fail, STOP at once and report in Spanish what you saw. Never fix it yourself by editing a file that is not listed in "Files you may create or modify", and never add a `namespace`, `using`, `global using` or `global::` that the prompt does not write.
- Every constant, every member and every step that the contract lists must be in your code. Each exit of a method (a `return` or a `throw`) that the contract writes as its own step is its own statement.
- A class has only the members in its table. When a prompt names another file as context, never copy a member, a helper or a field from it. The Verification counts the lines with `public `, `private `, `protected ` and `internal ` of each new file: the counts must be exactly the ones the prompt shows.
- When a prompt inserts or replaces lines in an existing file, its Verification prints them with `sed -n`: the output must be exactly the one the prompt shows. If a line is one position above or below, move it before you report.
- Every literal form the contract writes is mandatory as written: complete declarations, constants (`const`, never a property), `using` declarations, constructor initializers such as `: base(options)`, attributes and calls with their arguments. When the contract inserts a line at a position, it goes exactly at that position.
- To delete a line means to remove it completely: never leave it empty. When a prompt modifies a file, it says how many lines the file has before and after the edit.
- The lambda passed to `Assert.Throws` contains only the action that throws. The arrange step goes before it, as its own statement.
- Each test has exactly the statements the prompt lists for it, in that order. Never add a statement, never copy a statement or a pattern from another test, and never declare a local variable that the prompt does not list (for example, a variable that only holds an argument).
- Write every call with exactly the arguments the prompt writes, in the same order. Never change an argument that the prompt does not change.
- When the prompt writes the same statement twice, write it twice. Never replace repeated statements with a loop that the prompt does not write.
- Every test method has its attribute lines right before its declaration, exactly as the prompt gives them: `[Fact]`, or `[Theory]` followed by its `[InlineData(...)]` lines. A test without its attribute compiles but never runs, so the solution has fewer tests than the prompt says: the Verification counts the attribute lines and the tests.
- Every count that the Verification shows (the lines with `;`, each exit such as `return null;`, the access modifiers and the line totals) must be exactly the number the prompt gives. A different count means that a step, a statement or a member is missing or extra: find it in the contract, fix it and run the Verification again before you report.
- A failing test is evidence, not a problem for you to solve. Never change a test, a test helper or a test context (for example, by adding `OnConfiguring`, a database, a member or a public accessor) to make it pass: report the failure and stop. Test helpers (sample entities, sample contexts, test doubles) have only the members the prompt lists, with the access modifiers it gives.
- When a prompt modifies an existing file, it quotes the current lines and their numbers and describes the change. Apply only that change.
- The list in "Files you may create or modify" is closed. No other file may be created, modified or deleted.
- If the contract seems incomplete or contradictory, STOP and report in Spanish what is missing. Never invent a type, a member or a behavior to fill the gap.
- Your report is not the acceptance. After you finish, Luis runs a verification script that checks the format of each file you wrote, the forbidden patterns, the build, every test by its name and `git status` line by line. It does not compare your code with any other code.

## Verified conventions

Verified in the repository from 30 November 2026 (TS-01-1, TS-01-3, TS-01-11, TS-01-4, TS-01-5, TS-01-6, TS-02-1, TS-02-2, TS-02-3, TS-02-6, TS-02-4, TS-02-5 and TS-05-1).

- **Stack:** .NET 10 (`net10.0`), C# `LangVersion latest`, ASP.NET Core 10, EF Core 10, SQL Server. Do not use APIs or patterns from older versions.
- **Solution:** `DanmaobTms.slnx`, with the SDK pinned in `global.json` (10.0.400).
- **Projects and references:**

  | Project | Path | References |
  | --- | --- | --- |
  | `DanmaobTms.Domain` | `src/DanmaobTms.Domain/` | none |
  | `DanmaobTms.Application` | `src/DanmaobTms.Application/` | Domain |
  | `DanmaobTms.Infrastructure` | `src/DanmaobTms.Infrastructure/` | Domain, Application |
  | `DanmaobTms.Api` | `src/DanmaobTms.Api/` (`Microsoft.NET.Sdk.Web`) | Application, Infrastructure |
  | `DanmaobTms.Tests` | `tests/DanmaobTms.Tests/` | the four projects above |

- **Packages of `DanmaobTms.Infrastructure`:** `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design` (only for the design-time tools), `Microsoft.Extensions.Localization.Abstractions`, `Microsoft.Extensions.Logging.Abstractions` and `Microsoft.Extensions.Options`, all 10.0.12, plus `System.Security.Cryptography.Pkcs` 10.0.13, pinned because the version that EF Core brings has known vulnerabilities.

- **Layer rules** (enforced by `tests/DanmaobTms.Tests/Architecture/LayerDependencyTests.cs`): Domain depends on no other layer; Application does not depend on Infrastructure or Api; Infrastructure does not depend on Api; Domain and Application do not depend on `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore` or `DanmaobCfdi`; nothing uses MediatR. No CQRS.
- **Build settings** (`src/Directory.Build.props`, imported by `tests/Directory.Build.props`): `Nullable enable` and every nullable warning is a build error; `ImplicitUsings disable`, so every `using` directive is written explicitly.
- **Code style** (`src/.editorconfig` and `tests/.editorconfig`; these are build errors):
  - file-scoped namespaces (`namespace X;`), never a namespace with braces (IDE0161);
  - an explicit access modifier on every type and member: `public`, `internal`, `protected` or `private` (IDE0040), interface members included (write `public` before each interface method).
- **Files:** UTF-8 without BOM, LF line endings, 4-space indentation, a final newline.
- **Forbidden in every file** (the verification rejects them, with their line number): `var` (declare every local variable with its explicit type, also in `foreach` and `using`); the null-forgiving operator `!` (handle a nullable value with `is null`, `is not null` or `??`; in a test, keep it in a nullable variable and check it with `Assert.NotNull`); `#pragma`; `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now` and `DateTimeOffset.UtcNow`; `global::`; MediatR.
- **Members:** every member goes inside its type; outside the type there are only the `using` directives and the namespace declaration.
- **Namespaces** follow the project name plus the folder path. Example: `tests/DanmaobTms.Tests/Architecture/LayerDependencyTests.cs` is in `DanmaobTms.Tests.Architecture`.
- **Layout of every new file**, from its first line: its `using` directives (exactly the ones the prompt lists, in that order), one empty line, its namespace line written exactly as the prompt gives it (for example `namespace DanmaobTms.Domain.Auditing;`), one empty line, then its type declaration. A file has exactly one namespace line. Never use `global using` or `global::`.
- **Tests:** xUnit 2.9.3 with `[Fact]`, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit.runner.visualstudio` 3.1.4, `NetArchTest.Rules` 1.3.2, `Microsoft.AspNetCore.Mvc.Testing` 10.0.12 and `Microsoft.EntityFrameworkCore.InMemory` 10.0.12. One test class per file.
- **Tests that need temporary files** create a folder under `AppContext.BaseDirectory` (for example `localization-tests/<guid>`) and delete it when they finish. Never use the system temporary folder.
- **API integration tests** use `DanmaobTms.Tests.Api.ApiFactory` (a `WebApplicationFactory<Program>` that supplies a test connection string, a file storage folder and an email outbox folder under `AppContext.BaseDirectory`) as an xUnit class fixture: `IClassFixture<ApiFactory>`. They never reach a real database.
- **API conventions** (ADR-06):
  - every route starts with `DanmaobTms.Api.Routing.ApiRoutes.V1` (`api/v1`); health is `/api/v1/health`;
  - every error response is `ProblemDetails` with a `code` extension, customized in `DanmaobTms.Api.Errors.ProblemDetailsCustomization`;
  - `DanmaobTms.Api.Errors.TenantNotResolvedExceptionHandler`, an `IExceptionHandler` registered with `AddExceptionHandler`, turns a `TenantNotResolvedException` (also when EF Core wraps it as an inner exception) into a 401 `ProblemDetails` with `code` `tenant_not_resolved` (`TenantNotResolvedExceptionHandler.Code`) and the title of `Errors.TenantNotResolved`, and logs a warning (ADR-06). Any other exception goes on to the default 500 handling (`internal_error`);
  - user-facing texts come from `IStringLocalizer` message keys, never literals;
  - every message key is a `public const string` in a static class whose name ends with `MessageKeys` (for example `DanmaobTms.Api.Errors.ErrorMessageKeys`), and its Spanish text lives in `src/DanmaobTms.Api/Localization/es.json`; `tests/DanmaobTms.Tests/Localization/MessageKeysTests.cs` fails when a key is missing from `es.json`;
  - `IStringLocalizer` is `DanmaobTms.Infrastructure.Localization.JsonStringLocalizer`, backed by `JsonMessageDictionary`: the dictionaries are published next to the API, reloaded when edited, and a missing key returns the key itself;
  - required configuration is validated at startup with `IValidateOptions<T>` and `ValidateOnStart()`; the message names the environment variable, never its value;
  - middleware order in `src/DanmaobTms.Api/Program.cs`: `UseRequestLocalization()` first, then `UseCors()`, then `UseExceptionHandler()` and `UseStatusCodePages()`.
- **CORS** (TS-01-4):
  - the allowed origins come from the `Cors:AllowedOrigins` configuration (environment variables `Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`, ...), bound to `DanmaobTms.Api.Configuration.CrossOriginOptions` and validated at startup by `CrossOriginOptionsValidator`: each one must be an exact origin such as `https://app.example.com` (no path, no trailing slash, never `*`);
  - `DanmaobTms.Api.Configuration.CrossOriginPolicy.Apply` builds the default policy of `Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions`: those origins, any header, any method and credentials (the web sends the refresh token cookie, ADR-03);
  - with no configured origins, no cross-origin request is allowed;
  - do not confuse `CrossOriginOptions` (ours, the configuration) with `CorsOptions` (ASP.NET Core, the policies).
- **File storage** (TS-01-5):
  - the abstraction lives in `DanmaobTms.Application.Files`: `IFileStorage` with `SaveAsync(Guid tenantId, Stream content, IReadOnlyCollection<FileType> allowedTypes, CancellationToken cancellationToken)` and `OpenReadAsync(Guid tenantId, Guid fileId, CancellationToken cancellationToken)`;
  - `FileType` is `Pdf`, `Xml`, `Jpeg` or `Png`, detected from the content by `FileTypeDetector`, never from the file name or the declared content type;
  - `SaveAsync` never throws for a bad file: it returns a `FileSaveResult` whose `ErrorMessageKey` is one of `FileMessageKeys` (`Files.Empty`, `Files.TooLarge`, `Files.TypeNotAllowed`), and it writes nothing unless the size and the type are valid;
  - the storage generates the file id (`Guid`); a caller never passes a path or a file name;
  - another company's file id returns `null` from `OpenReadAsync`, so the response never reveals that the file exists; `Guid.Empty` as tenant throws `ArgumentException`;
  - the implementation is `DanmaobTms.Infrastructure.Files.LocalFileStorage`, registered as a singleton in `Program.cs`, configured by `LocalFileStorageOptions` (section `FileStorage`: `RootPath`, required and absolute; `MaxFileSizeBytes`, 10485760 by default) and validated at startup by `LocalFileStorageOptionsValidator`; it writes `<RootPath>/<tenantId:N>/<fileId:N>`.
- **Email** (TS-01-6):
  - the abstraction lives in `DanmaobTms.Application.Email`: `IEmailSender` with `SendAsync(EmailMessage message, CancellationToken cancellationToken)`;
  - `EmailMessage` has a public constructor `(string to, string subject, string body)` that throws `ArgumentException` for a recipient that is not a single plain address, a blank subject or one with a line break, and a blank body; its properties `To`, `Subject` and `Body` are read-only. The body is plain text;
  - the implementation is `DanmaobTms.Infrastructure.Email.LocalEmailSender`, registered as a singleton in `Program.cs`, configured by `LocalEmailOptions` (section `Email`: `OutboxPath`, required and absolute) and validated at startup by `LocalEmailOptionsValidator`. It never sends anything to the network: it writes each message as `<OutboxPath>/<guid:N>.txt`, UTF-8 without BOM, with the lines `To:` and `Subject:`, an empty line and the body;
  - a real provider will be another implementation of `IEmailSender`; the code that sends email never knows which one is registered.
- **Entities** (ADR-02; base types in `DanmaobTms.Domain.Common` since TS-02-1):
  - `Entity` is the abstract base of every entity: it owns `Guid Id { get; }`, assigned with `Guid.NewGuid()` by its protected parameterless constructor, so an entity has its identity before it is saved;
  - `ITenantOwned` declares `Guid TenantId { get; }`; it marks the company (tenant) data and will activate the tenant filter;
  - every company entity derives from the abstract `TenantOwnedEntity` (`Entity` plus `ITenantOwned`). Its protected constructor receives the `tenantId` and throws `ArgumentException` with parameter name `tenantId` when it is `Guid.Empty`, so a company entity cannot exist without its company; its protected parameterless constructor is only for EF Core;
  - every concrete entity has a public constructor that validates its arguments with `ArgumentException`, plus a protected parameterless constructor for EF Core;
  - no public setters (also no public `init`) and no static `Create` methods;
  - `tests/DanmaobTms.Tests/Architecture/EntityConventionTests.cs` enforces the last three rules for every type of `DanmaobTms.Domain` that derives from `Entity`.
- **Identity** (ADR-01; namespace `DanmaobTms.Domain.Identity` since TS-02-4):
  - `CustomerAccount` (`Name`, `IsActive`), `Tenant` (`CustomerAccountId`, `Rfc`, `LegalName`, `IsActive`) and `User` (`CustomerAccountId`, `Email`, `DisplayName`, `IsActive`) are platform data: public, not sealed, deriving from `Entity` and NOT from `TenantOwnedEntity`, so they have no `TenantId`, no company filter, and the write interceptor saves them without an active company;
  - their public constructors trim the text, store the RFC in upper case and the email in lower case, and throw `ArgumentException` with an English message and the parameter name; they start active, and `Deactivate()` is the logical delete (ADR-01, point 9). The RFC check is only its length (12 or 13) and the email check only the `@`;
  - `TenantMembership` (a user's access to a company: `CustomerAccountId`, `UserId`, `IsActive`), `Role` (`Name`, `IsSystem`) and `MembershipRole` (a role assigned to an access: `MembershipId`, `RoleId`) are company data: they derive from `TenantOwnedEntity`, so they have `TenantId`, the company filter and the write barrier. Their constructors receive the related entities and throw `ArgumentException` when an access crosses accounts or an assignment crosses companies (ADR-01, point 2);
  - their mappings live in `src/DanmaobTms.Infrastructure/Persistence/Configurations/` (one `IEntityTypeConfiguration<T>` per entity, every property mapped explicitly): tables `CustomerAccounts`, `Tenants` and `Users` in `dbo`; `Id` never generated by the database; the email unique in the whole platform; the RFC unique only among active companies (filter `[IsActive] = 1`); `Tenant` and `User` have the alternate key (`Id`, `CustomerAccountId`) and a restricted relation to `CustomerAccount` without navigation properties. Tables `TenantMemberships`, `Roles` and `MembershipRoles`: composite foreign keys enforce the same-account rule in the database (`TenantMembership` to `Tenant` and to `User` through (`Id`, `CustomerAccountId`)) and the same-company rule (`MembershipRole` to `TenantMembership` and to `Role` through their alternate keys (`Id`, `TenantId`)); one access per user and company, role names unique per company, a role assigned once per access; every relation is `DeleteBehavior.Restrict` and has no navigation property;
  - `tests/DanmaobTms.Tests/Persistence/IdentityModelTests.cs` checks that mapping on the design-time model (`IDesignTimeModel`) of a `TmsDbContext` with the in-memory provider, including the principal entity, the foreign key, the principal key and the delete behavior of EVERY configured relation. A new relation gets its row in `Model_Relationship_PointsToItsPrincipal`;
  - the migration `IdentityModel` (after `InitialCreate`) creates the six tables in `dbo`; it never touches the `sat` schema.
- **Persistence and tenancy** (ADR-02, TS-02-2, TS-02-3 and TS-02-6):
  - `DanmaobTms.Application.Tenancy.ICurrentTenant` gives the active company of the request (`Guid TenantId`), never a default value. When there is none it throws `DanmaobTms.Application.Tenancy.TenantNotResolvedException`, a sealed `InvalidOperationException` whose message is `TenantNotResolvedException.DefaultMessage` (`No active tenant has been resolved for this request.`);
  - the API registers `DanmaobTms.Api.Tenancy.ClaimsCurrentTenant` (TS-02-5, ADR-03 point 3), with `AddHttpContextAccessor()`. It reads the active company only from the authenticated identity of the current request: exactly one claim `tenant_id` (`ClaimsCurrentTenant.TenantIdClaimType`) holding a non-empty `Guid`. With no request, an unauthenticated user, no claim, two or more claims, or a value that is not a non-empty `Guid`, it throws `TenantNotResolvedException`. The company never comes from a header, the route, the query string or the body. The access token that carries the claim arrives with US-02-1;
  - `DanmaobTms.Infrastructure.Tenancy.UnresolvedCurrentTenant` (always throws `InvalidOperationException`) is no longer registered in the API: only `TmsDbContextFactory` (design time) and some tests use it;
  - `DanmaobTms.Infrastructure.Persistence.TmsDbContext` (not sealed) has one public constructor, `TmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant, ICurrentUser currentUser, TimeProvider timeProvider) : base(options)`; a test context that derives from it passes `new SystemCurrentUser()` and `TimeProvider.System` unless it tests the audit. It applies the entity configurations of the Infrastructure assembly and, as the last step of `OnModelCreating`, its private `ApplyTenantFilters`: every root entity type that implements `ITenantOwned` gets the named query filter `TmsDbContext.TenantFilterName` (`TenantFilter`), `TenantId` equal to `CurrentTenantId`. Any change to `OnModelCreating` keeps that call last;
  - writing is protected by `DanmaobTms.Infrastructure.Persistence.TenantWriteInterceptor`, a `SaveChangesInterceptor` that `TmsDbContext` registers itself in its `OnConfiguring` with its own `ICurrentTenant`, so every context has it (API, design-time tools and tests). Before every `SaveChanges` and `SaveChangesAsync` (one shared private method, rule 14.4) it reads the tracked `ITenantOwned` entries that are added, modified or deleted; if there are none it does not read the active company, so platform data (accounts, companies, users) can be saved without one; otherwise it reads the active company (which throws when there is none) and throws `InvalidOperationException` with `TenantWriteInterceptor.ForeignTenantMessage` if any of them belongs to another company. Nothing is saved, and the message never names the entity or the company;
  - `tests/DanmaobTms.Tests/Persistence/TenantWriteInterceptorTests.cs` proves that barrier: adding, modifying or deleting another company's entity (also with `SaveChangesAsync`) throws and saves nothing, the own company saves, and data without a company saves with no active company;
  - `tests/DanmaobTms.Tests/Persistence/TenantQueryFilterTests.cs` checks that every company entity has the filter and that a query without an active company throws with the message `No active tenant has been resolved for this request.`; its private sample context derives from `TmsDbContext` and gets the EF Core in-memory provider only from the options passed to its constructor. Tests never use SQL Server;
  - `tests/DanmaobTms.Tests/Persistence/TenantIsolationTests.cs` is the isolation proof between two companies (ADR-02): it saves records of two companies in one in-memory database and checks that each company sees only its own records and that a third company sees none. It must keep passing in every deliverable;
  - a test that needs an active company uses `DanmaobTms.Tests.Tenancy.FixedCurrentTenant` (`tests/DanmaobTms.Tests/Tenancy/FixedCurrentTenant.cs`), an `ICurrentTenant` whose public constructor receives the `tenantId` (it throws `ArgumentException` with parameter name `tenantId` when it is `Guid.Empty`) and returns it from `TenantId`. It is a test double: production code never uses it;
  - tables go in the `dbo` schema; the migrations live in `src/DanmaobTms.Infrastructure/Persistence/Migrations/` (generated code: never edit them), with their history in `dbo.__EFMigrationsHistory`. The `sat` schema belongs to DANMAOB_CFDI and has its own history; never map or touch it;
  - `TmsDbContextFactory` is only for the design-time tools (`dotnet ef`), which Luis runs; it reads the connection string from the environment variable `ConnectionStrings__DanmaobTms`;
  - the API registers `ICurrentTenant`, `ICurrentUser` and `TmsDbContext` as scoped services; the context uses SQL Server with the connection string of `DatabaseOptions`.
- **Auditing** (TS-05-1):
  - `DanmaobTms.Domain.Common.IAudited` (`public Guid Id { get; }`) marks the entities whose changes are audited; `Entity` already gives the `Id`, so an entity is marked by adding `IAudited` to its declaration;
  - `DanmaobTms.Domain.Common.SensitiveDataAttribute` (sealed, only on properties, inherited) marks a property whose value is never written to the audit;
  - `DanmaobTms.Domain.Auditing.AuditOperation` is `Created = 1`, `Modified = 2` and `Deleted = 3`;
  - `DanmaobTms.Domain.Auditing.AuditEntry` (an `Entity`, no `TenantId` filter: it does not implement `ITenantOwned`) keeps `TenantId`, `CustomerAccountId` and `UserId` (all `Guid?`, never `Guid.Empty`), `EntityName`, `EntityId`, `Operation`, `OldValues` and `NewValues` (`string?`, JSON with only the changed properties; a created entry has only new values and a deleted one only old values) and `OccurredAt` (`DateTimeOffset` in UTC). Its public constructor validates all of that with `ArgumentException`;
  - `DanmaobTms.Application.Identity.ICurrentUser` gives the user of the change (`Guid? UserId`); `null` means the system. The API registers `DanmaobTms.Api.Identity.ClaimsCurrentUser` (scoped), which reads exactly one claim `sub` (`ClaimsCurrentUser.UserIdClaimType`) of the authenticated identity; `DanmaobTms.Infrastructure.Identity.SystemCurrentUser` always returns `null` and is used by the design-time factory and by the test contexts. The API also registers `TimeProvider.System` as the `TimeProvider` singleton; code that needs the time receives a `TimeProvider`, never `DateTime.Now`;
  - `DanmaobTms.Infrastructure.Persistence.AuditInterceptor` (a `SaveChangesInterceptor`, one shared private method for `SavingChanges` and `SavingChangesAsync`) adds, in the same save, one `AuditEntry` for each `IAudited` entity that is added, modified or deleted: `TenantId` from `ITenantOwned`, `CustomerAccountId` from a property with that name, `UserId` from `ICurrentUser`, `OccurredAt` from `TimeProvider.GetUtcNow()`, `EntityName` the class name, and the values as a JSON object of property name and value (all of them for a created or deleted entity, only the modified ones for a modified entity, `***` (`AuditInterceptor.MaskedValue`) for a `[SensitiveData]` property);
  - `TmsDbContext` registers it in its `OnConfiguring`, right after the write barrier, so every context audits. To mark a new entity as audited, add `IAudited` to its declaration; mark a property that must never reach the audit (a password hash, a token) with `[SensitiveData]`;
  - the audited entities are `Tenant`, `User`, `TenantMembership`, `Role` and `MembershipRole` (`tests/DanmaobTms.Tests/Domain/Identity/AuditedIdentityTests.cs`); `CustomerAccount` is not audited;
  - `AuditEntryConfiguration` maps the table `AuditEntries` (migration `AuditEntries`): `EntityName` up to 100 characters, `Operation` stored as its name (up to 20), the JSON values without maximum length, indexes (`TenantId`, `OccurredAt`) and (`EntityName`, `EntityId`), no relation and no filter. `tests/DanmaobTms.Tests/Persistence/AuditEntryModelTests.cs` checks that mapping and `AuditInterceptorTests.cs` proves the interceptor with sample entities.
- **Paths:** when you create or edit a file, pass the tool the absolute path exactly as the prompt writes it, starting with `/Users/luisortiz/Desarrollo/DANMAOB/DANMAOB_TMS/Net/` (the leading `/` included). A path without the leading `/` creates a wrong folder `Net/Users/...`; if that happens, stop and report it in Spanish, and do not delete or move anything.
- **Never edit** `.csproj`, `.slnx`, `Directory.Build.props`, `.editorconfig`, `.gitignore` or `global.json`, and never add, remove or update a NuGet package, unless a prompt explicitly lists that file.
- **`DanmaobCfdi/`** (when it exists) is a copy of another product's component. Never read or modify it.

## Environment

- macOS on Apple silicon, zsh. .NET SDK 10.0.400.
- The repository root is the parent folder of `Net/`. Run every command from `/Users/luisortiz/Desarrollo/DANMAOB/DANMAOB_TMS/Net/`.
- Commands you may run when a prompt's Verification section asks for them:
  - `dotnet build DanmaobTms.slnx --nologo`
  - `dotnet test DanmaobTms.slnx --nologo`
  - `git status --porcelain --untracked-files=all` (its paths start with `Net/`, because the repository root is the parent folder)
- Commands you must never run: any other git command, `dotnet ef`, `dotnet clean`, `dotnet add`, `dotnet new`, `dotnet restore`, `docker`, `sudo`.
- The database runs in Docker and is off by default. You never connect to it, and no test goes directly to the database.

## Architecture decisions

The ADRs live in `docs/adr/`. Read one only when a prompt tells you to.

| ADR | Subject |
| --- | --- |
| `ADR-01-cuenta-cliente-e-identidad.md` | Customer account, users and access per company |
| `ADR-02-almacenamiento-multi-tenant.md` | Multi-tenant storage and entity conventions |
| `ADR-03-autenticacion-y-tokens.md` | Authentication, sessions and tokens |
| `ADR-04-identidad-de-plataforma.md` | Platform identity (Super Admin) |
| `ADR-05-medicion-de-timbres.md` | Stamp consumption metering |
| `ADR-06-contrato-de-errores-y-mensajes.md` | Error contract, messages and API versioning |
| `ADR-07-modelo-de-tarifas.md` | Generic rate (tariff) model |
| `ADR-08-modelo-de-orden-y-viaje.md` | Generic service order and trip model |
| `ADR-09-pago-y-liquidacion-del-operador.md` | Generic driver pay and settlement model |
| `ADR-10-limite-liquidacion-facturacion-cobranza.md` | Boundary between settlement, invoicing and collections |
