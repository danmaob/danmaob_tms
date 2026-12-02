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
- SQL Server 2022 en Docker, con la base `DanmaobTms`.
- La herramienta `dotnet ef` 10.0.12 (`dotnet tool install --global dotnet-ef --version 10.0.12`), solo para generar y aplicar migraciones.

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
| `Localization__Path` | No | Carpeta de los diccionarios de mensajes; por omisión, `Localization` junto a la API |
| `Localization__DefaultCulture` | No | Idioma por omisión de los mensajes; por omisión, `es` |
| `Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`, … | No | Orígenes de la web que pueden llamar a la API desde otro origen (CORS); por omisión, ninguno |
| `FileStorage__RootPath` | Sí | Carpeta absoluta donde la API guarda los archivos (XML, PDF y fotos), fuera del repositorio y de la carpeta publicada de la API |
| `FileStorage__MaxFileSizeBytes` | No | Tamaño máximo de cada archivo, en bytes; por omisión, `10485760` (10 MB) |
| `Email__OutboxPath` | Sí | Carpeta absoluta donde la implementación local deja los correos de sistema para revisarlos, fuera del repositorio |

### CORS

La web y la API pueden vivir en orígenes distintos, por ejemplo `https://app.<dominio>` y `https://api.<dominio>`. Cada ambiente declara los orígenes de su web, uno por variable:

- Cada origen se escribe exacto: esquema, dominio y puerto solo si no es el estándar, sin ruta ni diagonal final (`https://app.<dominio>`, no `https://app.<dominio>/`).
- No se acepta `*`: la web envía la cookie del refresh token (ADR-03), así que la API autoriza credenciales solo a los orígenes declarados.
- Si un origen no tiene ese formato, la API no arranca y el mensaje nombra la variable.
- Sin orígenes declarados, la API no autoriza solicitudes de otros orígenes. En desarrollo local no hace falta declararlos: la web llama a la API por el proxy de Vite, en el mismo origen.

### Archivos

Los XML, PDF y fotos que suben los usuarios se guardan detrás de la abstracción `IFileStorage`. La implementación actual es local, en disco (`LocalFileStorage`); otra implementación, por ejemplo en la nube, la sustituiría sin tocar el resto del código.

- Cada empresa tiene su propia carpeta dentro de `FileStorage__RootPath` y cada archivo un identificador que genera la API. Una empresa no puede abrir el archivo de otra: la API responde como si no existiera.
- Antes de guardar, la API revisa el tamaño y el tipo real del contenido (PDF, XML, JPEG o PNG), no el nombre ni el tipo que declara el navegador. Si no cumple, no guarda nada y responde con un mensaje de `Files.*`.
- La carpeta debe estar fuera del repositorio y de la carpeta publicada de la API, y debe entrar en los respaldos del ambiente.
- Si `FileStorage__RootPath` falta o no es una ruta absoluta, la API no arranca y el mensaje nombra la variable.

### Correo

Los correos de sistema (por ejemplo, el restablecimiento de contraseña) se envían detrás de la abstracción `IEmailSender`. La implementación actual es local (`LocalEmailSender`): no envía nada a internet, sino que deja cada correo como un archivo de texto en `Email__OutboxPath`, con su destinatario, su asunto y su cuerpo, para revisarlo. Cuando se elija un proveedor real, será otra implementación de la misma abstracción.

- Cada correo es un archivo `.txt` con nombre único; el más reciente es el de fecha de modificación más nueva.
- El destinatario debe ser una sola dirección y el asunto una sola línea: así nadie puede agregar destinatarios ocultos a través de un dato capturado.
- Si `Email__OutboxPath` falta o no es una ruta absoluta, la API no arranca y el mensaje nombra la variable.

## Ejecutar en local

El puerto 5000 lo ocupa AirPlay Receiver, así que la API se publica en otro puerto. La cadena de conexión va entre comillas simples porque zsh interpreta los `;`. Los archivos se guardan en `/Users/luisortiz/Desarrollo/DANMAOB/archivos-tms` y los correos en `/Users/luisortiz/Desarrollo/DANMAOB/correos-tms`, ambos fuera del repositorio; la API crea las carpetas cuando las necesita:

```
ConnectionStrings__DanmaobTms='Server=localhost,1433;Database=DanmaobTms;User Id=<usuario>;Password=<contraseña>;TrustServerCertificate=True' FileStorage__RootPath='/Users/luisortiz/Desarrollo/DANMAOB/archivos-tms' Email__OutboxPath='/Users/luisortiz/Desarrollo/DANMAOB/correos-tms' ASPNETCORE_URLS='http://localhost:5080' dotnet run --project src/DanmaobTms.Api
```

La salud responde en `http://localhost:5080/api/v1/health`. Los errores siguen el contrato del ADR-06 (`application/problem+json` con `code`).

Ambientes: desarrollo local (`Development`), pruebas (`Staging`) y producción (`Production`).

## Base de datos

El backend usa EF Core con SQL Server. Las tablas del producto van en el esquema `dbo` y sus migraciones en `src/DanmaobTms.Infrastructure/Persistence/Migrations/`, con su historial en `dbo.__EFMigrationsHistory`. El esquema `sat` pertenece a DANMAOB_CFDI, tiene su propio historial y se aplica con su procedimiento; las migraciones del TMS no lo tocan.

Toda entidad de empresa (`ITenantOwned`) recibe el filtro `TenantFilter` (ADR-02): una consulta solo ve los datos de la empresa activa, y sin empresa activa la consulta falla con un error explícito.

Para aplicar las migraciones pendientes a la base local, con Docker encendido y desde esta carpeta (la cadena va entre comillas simples y solo en este comando):

```
ConnectionStrings__DanmaobTms='Server=localhost,1433;Database=DanmaobTms;User Id=<usuario>;Password=<contraseña>;TrustServerCertificate=True' dotnet ef database update --project src/DanmaobTms.Infrastructure --startup-project src/DanmaobTms.Infrastructure
```

Las migraciones nuevas las genera un paso de cada paquete, nunca a mano.

## Mensajes de la API

La API traduce sus mensajes con un diccionario JSON por idioma (ADR-06). El original está en `src/DanmaobTms.Api/Localization/es.json` y se publica junto a la API, en `Localization/es.json`.

- Para corregir un texto en un ambiente, edita `Localization/es.json` junto a la API publicada: la API lo vuelve a cargar sin reiniciarse. Si el archivo editado no es un JSON válido, conserva la versión anterior y lo registra en el log. Lleva el mismo cambio al original del repositorio.
- La API no arranca si falta el diccionario del idioma por omisión, y el mensaje nombra el archivo.
- Si falta una clave, la API responde con la clave misma y lo registra como advertencia.
- Toda clave nueva se declara en una clase `*MessageKeys` y se agrega a `es.json`; una prueba falla si falta.

## Decisiones de arquitectura

| ADR | Tema |
| --- | --- |
| [ADR-01](docs/adr/ADR-01-cuenta-cliente-e-identidad.md) | Cuenta Cliente, identidad de usuarios y acceso por empresa |
| [ADR-02](docs/adr/ADR-02-almacenamiento-multi-tenant.md) | Almacenamiento multi-tenant y convenciones de entidades |
| [ADR-03](docs/adr/ADR-03-autenticacion-y-tokens.md) | Autenticación, sesiones y tokens |
| [ADR-04](docs/adr/ADR-04-identidad-de-plataforma.md) | Identidad mínima de plataforma (Super Admin) |
| [ADR-05](docs/adr/ADR-05-medicion-de-timbres.md) | Medición de timbres consumidos |
| [ADR-06](docs/adr/ADR-06-contrato-de-errores-y-mensajes.md) | Contrato de errores, mensajes y versionado de la API |
| [ADR-07](docs/adr/ADR-07-modelo-de-tarifas.md) | Modelo genérico de tarifas |
| [ADR-08](docs/adr/ADR-08-modelo-de-orden-y-viaje.md) | Modelo genérico de orden y viaje |
| [ADR-09](docs/adr/ADR-09-pago-y-liquidacion-del-operador.md) | Modelo genérico de pago y liquidación del operador |
| [ADR-10](docs/adr/ADR-10-limite-liquidacion-facturacion-cobranza.md) | Límite entre liquidación, facturación y cobranza |

## Componente fiscal

Los CFDI se leen, preparan, timbran y cancelan con DANMAOB_CFDI, cuya copia vivirá en `DanmaobCfdi/`. La copia nunca se edita aquí: se reemplaza completa con el script del componente.
