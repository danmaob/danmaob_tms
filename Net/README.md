# DANMAOB_TMS — Backend (.NET)

API REST de DANMAOB_TMS, el TMS de DANMAOB para empresas mexicanas de autotransporte de carga. Es el contrato único para la web (React) y, en el release 2, para la app móvil de operadores (.NET MAUI).

## Estructura

| Carpeta | Contenido |
| --- | --- |
| `src/DanmaobTms.Domain` | Entidades y reglas del dominio |
| `src/DanmaobTms.Application` | Casos de uso y abstracciones |
| `src/DanmaobTms.Infrastructure` | Persistencia (EF Core y SQL Server), archivos, correo e integraciones |
| `src/DanmaobTms.Api` | API REST de ASP.NET Core |
| `tests/DanmaobTms.Tests` | Pruebas con xUnit, incluidas las reglas de arquitectura |
| `docs/adr` | Decisiones de arquitectura |

Clean Architecture: Domain no depende de nada; Application solo de Domain; Infrastructure de Application y Domain; Api de Application e Infrastructure. Las pruebas de `tests/DanmaobTms.Tests/Architecture` lo comprueban.

## Requisitos

- SDK de .NET 10.0.400 (fijado en `global.json`).
- SQL Server 2022 en Docker, cuando existan la base y las migraciones.

## Compilar y probar

Desde esta carpeta:

```
dotnet build DanmaobTms.slnx --nologo
```

```
dotnet test DanmaobTms.slnx --nologo
```

## Configuración

La configuración sensible se pasa por variables de entorno en el comando; no se usan user-secrets. La API valida al arrancar la configuración requerida y se detiene si falta algo, nombrando la variable sin mostrar su valor.

| Variable | Requerida | Uso |
| --- | --- | --- |
| `ConnectionStrings__DanmaobTms` | Sí | Cadena de conexión a SQL Server (base `DanmaobTms`) |

## Ejecutar en local

El puerto 5000 lo ocupa AirPlay Receiver, así que la API se publica en otro puerto. La cadena de conexión va entre comillas simples porque zsh interpreta los `;`:

```
ConnectionStrings__DanmaobTms='Server=localhost,1433;Database=DanmaobTms;User Id=<usuario>;Password=<contraseña>;TrustServerCertificate=True' ASPNETCORE_URLS='http://localhost:5080' dotnet run --project src/DanmaobTms.Api
```

La salud responde en `http://localhost:5080/api/v1/health`. Los errores siguen el contrato del ADR-06 (`application/problem+json` con `code`).

Ambientes: desarrollo local (`Development`), pruebas (`Staging`) y producción (`Production`).

## Decisiones de arquitectura

| ADR | Tema |
| --- | --- |
| [ADR-01](docs/adr/ADR-01-cuenta-cliente-e-identidad.md) | Cuenta Cliente, identidad de usuarios y acceso por empresa |
| [ADR-02](docs/adr/ADR-02-almacenamiento-multi-tenant.md) | Almacenamiento multi-tenant y convenciones de entidades |
| [ADR-03](docs/adr/ADR-03-autenticacion-y-tokens.md) | Autenticación, sesiones y tokens |
| [ADR-04](docs/adr/ADR-04-identidad-de-plataforma.md) | Identidad mínima de plataforma (Super Admin) |
| [ADR-05](docs/adr/ADR-05-medicion-de-timbres.md) | Medición de timbres consumidos |
| [ADR-06](docs/adr/ADR-06-contrato-de-errores-y-mensajes.md) | Contrato de errores, mensajes y versionado de la API |

## Componente fiscal

Los CFDI se leen, preparan, timbran y cancelan con DANMAOB_CFDI, cuya copia vivirá en `DanmaobCfdi/`. La copia nunca se edita aquí: se reemplaza completa con el script del componente.
