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

La configuración sensible se pasa por variables de entorno en el comando; no se usan user-secrets. La API valida al arrancar la configuración requerida y se detiene si falta algo. Las variables se documentan aquí conforme se agregan.

Ambientes: desarrollo local (`Development`), pruebas (`Staging`) y producción (`Production`).

## Decisiones de arquitectura

| ADR | Tema |
| --- | --- |
| [ADR-01](docs/adr/ADR-01-cuenta-cliente-e-identidad.md) | Cuenta Cliente, identidad de usuarios y acceso por empresa |
| [ADR-02](docs/adr/ADR-02-almacenamiento-multi-tenant.md) | Almacenamiento multi-tenant y convenciones de entidades |
| [ADR-03](docs/adr/ADR-03-autenticacion-y-tokens.md) | Autenticación, sesiones y tokens |
| [ADR-04](docs/adr/ADR-04-identidad-de-plataforma.md) | Identidad mínima de plataforma (Super Admin) |
| [ADR-05](docs/adr/ADR-05-medicion-de-timbres.md) | Medición de timbres consumidos |

## Componente fiscal

Los CFDI se leen, preparan, timbran y cancelan con DANMAOB_CFDI, cuya copia vivirá en `DanmaobCfdi/`. La copia nunca se edita aquí: se reemplaza completa con el script del componente.
