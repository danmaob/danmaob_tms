# DANMAOB_TMS — Net (backend)

This folder is the .NET backend of DANMAOB_TMS, a transport management system for Mexican trucking companies. You (DEV JR) only write the C# code that each prompt dictates. Everything that is not code (documents, packages, migrations, configuration files, Docker) is done by Luis. Each prompt is self-contained: when a prompt and this file differ, the prompt wins.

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

1. Do not invent classes, methods, properties, endpoints, files or tests that are not named in the prompt.
2. Do not touch, delete, reformat or "clean up" any file that is not listed in the prompt's "Files you may create or modify". Never modify anything under `DanmaobCfdi/`.
3. Do not run `dotnet clean` and do not delete `bin/` or `obj/` folders.
4. Do not run any git command except the single `git status` command in the prompt's Verification section.
5. Do not run `dotnet ef`. Migrations are generated by Luis.
6. If a file you must create already exists, or an anchor line quoted in a prompt is not found exactly as written, STOP and report in Spanish.
7. When the build or the tests fail, paste the literal error output and stop. Do not add your own diagnosis and do not attempt any fix.
8. Do not create or propose tests unless the prompt names them.
9. Every identifier and literal written between backticks in a prompt is mandatory, character for character.
10. Do not add comments, XML documentation, logging, validation, attributes or `using` directives beyond what the prompt specifies.
11. Your loaded skills are general guidance only. If a skill suggests something the prompt does not ask for, the prompt wins.
12. Never rewrite a whole existing file: apply only the edits the prompt specifies, at the anchors it quotes.
13. Indent with 4 spaces, never tabs.

## How prompts work

- A prompt has these sections: the restriction block, "Hard rules", "Files you may create or modify", "Task", "Repository facts", "Verification" and "Completion report". Do only what "Task" says, in its order.
- The list in "Files you may create or modify" is closed. No other file may be created, modified or deleted.
- Write the completion report only in your chat answer. Never create a file for the report.
- Your report is not the acceptance. Luis runs a verification script after you finish that compares every file you wrote with the dictated content, builds, runs the tests and checks `git status` line by line.

## Verified conventions

Verified in the repository from 30 November 2026 (TS-01-1, TS-01-3, TS-01-11, TS-01-4, TS-01-5 and TS-01-6).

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

- **Packages of `DanmaobTms.Infrastructure`:** `Microsoft.Extensions.Localization.Abstractions`, `Microsoft.Extensions.Logging.Abstractions` and `Microsoft.Extensions.Options`, all 10.0.12.

- **Layer rules** (enforced by `tests/DanmaobTms.Tests/Architecture/LayerDependencyTests.cs`): Domain depends on no other layer; Application does not depend on Infrastructure or Api; Infrastructure does not depend on Api; Domain and Application do not depend on `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore` or `DanmaobCfdi`; nothing uses MediatR. No CQRS.
- **Build settings** (`src/Directory.Build.props`, imported by `tests/Directory.Build.props`): `Nullable enable` and every nullable warning is a build error; `ImplicitUsings disable`, so every `using` directive is written explicitly.
- **Code style** (`src/.editorconfig` and `tests/.editorconfig`; these are build errors):
  - file-scoped namespaces (`namespace X;`), never a namespace with braces (IDE0161);
  - an explicit access modifier on every type and member: `public`, `internal`, `protected` or `private` (IDE0040), interface members included (write `public` before each interface method).
- **Files:** UTF-8 without BOM, LF line endings, 4-space indentation, a final newline.
- **Namespaces** follow the project name plus the folder path. Example: `tests/DanmaobTms.Tests/Architecture/LayerDependencyTests.cs` is in `DanmaobTms.Tests.Architecture`.
- **Tests:** xUnit 2.9.3 with `[Fact]`, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit.runner.visualstudio` 3.1.4, `NetArchTest.Rules` 1.3.2 and `Microsoft.AspNetCore.Mvc.Testing` 10.0.12. One test class per file.
- **Tests that need temporary files** create a folder under `AppContext.BaseDirectory` (for example `localization-tests/<guid>`) and delete it when they finish. Never use the system temporary folder.
- **API integration tests** use `DanmaobTms.Tests.Api.ApiFactory` (a `WebApplicationFactory<Program>` that supplies a test connection string, a file storage folder and an email outbox folder under `AppContext.BaseDirectory`) as an xUnit class fixture: `IClassFixture<ApiFactory>`. They never reach a real database.
- **API conventions** (ADR-06):
  - every route starts with `DanmaobTms.Api.Routing.ApiRoutes.V1` (`api/v1`); health is `/api/v1/health`;
  - every error response is `ProblemDetails` with a `code` extension, customized in `DanmaobTms.Api.Errors.ProblemDetailsCustomization`;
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
- **Entities** (ADR-02; they apply once `DanmaobTms.Domain.Common` exists):
  - every entity derives from `DanmaobTms.Domain.Common.Entity`, which owns `Guid Id { get; }`;
  - every company (tenant) entity derives from `DanmaobTms.Domain.Common.TenantOwnedEntity` and therefore implements `ITenantOwned` with `Guid TenantId { get; }`;
  - a public constructor that validates its arguments with `ArgumentException`, plus a protected parameterless constructor for EF Core;
  - no public setters and no static `Create()` methods.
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
