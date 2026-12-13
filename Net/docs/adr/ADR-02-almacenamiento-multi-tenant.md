# ADR-02: Estrategia de almacenamiento multi-tenant y convenciones de entidades

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-02-2

## Contexto

El backend impone el aislamiento entre empresas desde la primera entrega, aunque la instancia privada tenga un solo cliente (4.3; RFP 8.1). La sección 4.3 traía una propuesta inicial que no era decisión:

- base compartida con TenantId;
- filtros globales de EF Core;
- Row-Level Security como segunda barrera;
- un catálogo de tenants que permita mover un cliente a una base dedicada.

Los catálogos del SAT viven en el esquema `sat`, que crea y actualiza DANMAOB_CFDI con su propio historial (decisión 35). El TMS no mapea esas tablas; las consulta con `ISatCatalogQuery` (guía de incorporación 5.4).

Hay dos lecciones de TISAX que pesan aquí:

- **14.3:** el método de filtros quedó sin invocar y nada se filtraba por tenant.
- **14.5:** nunca un mecanismo temporal inseguro para resolver el tenant.

El ADR-01 define qué tipos son de una empresa y cuáles no.

## Decisión

1. **Una base compartida por despliegue**, con una columna `TenantId` en cada tabla de empresa. La instancia privada es una base con una Cuenta Cliente y sus empresas. Las tablas del producto van en el esquema `dbo`.
2. **Primera barrera: filtros globales de EF Core.**
   - Toda entidad que implementa `ITenantOwned` recibe su filtro por reflexión, en un único método que se invoca **al final** de `OnModelCreating`.
   - Dos pruebas obligatorias:
     - una confirma que cada entidad `ITenantOwned` tiene su filtro (llegó con TS-02-2);
     - otra confirma el aislamiento entre dos empresas (llegó con TS-02-3).
3. **Escritura protegida.** Un `SaveChangesInterceptor` rechaza guardar una entidad de empresa cuyo `TenantId` no sea el de la empresa activa. La lógica vive en un solo método privado compartido por las versiones síncrona y asíncrona (14.4).
4. **Empresa activa.**
   - Una abstracción `ICurrentTenant` (en Application) la entrega por solicitud. El mecanismo para resolverla lo decide el ADR-03.
   - Sin empresa activa, consultar o guardar una entidad de empresa lanza una excepción explícita. No hay valor por omisión (14.5).
5. **Excepciones al filtro, nombradas y en un solo lugar:**
   - la lectura de accesos al autenticarse (ADR-01, punto 11);
   - las operaciones de la administración de plataforma (ADR-04).

   Solo esos métodos usan `IgnoreQueryFilters()`. En cualquier otro lugar está prohibido.

   **Empresa activa explícita en el alta de plataforma (US-03-2).** El alta de una empresa escribe los datos de la empresa que acaba de crear (accesos, roles, permisos, Matriz y series) sin que haya una empresa activa en la solicitud. Para ese único guardado, el servicio del alta crea su propio `TmsDbContext` con `ExplicitCurrentTenant`, que fija como activa la empresa nueva, y con `SystemCurrentUser`. La barrera de escritura no cambia: rechaza cualquier entidad de otra empresa. Ningún otro servicio usa `ExplicitCurrentTenant`.
6. **Tablas sin `TenantId`:** `CustomerAccount`, `Tenant`, `User`, las tablas de plataforma y el catálogo de permisos. Su acceso lo controla la aplicación, acotado a la cuenta.
7. **Esquema `sat`:** queda fuera del `DbContext` del TMS, del filtro de tenant y de cualquier política de Row-Level Security. Lo aplica `ISatSchemaMigrator` en el despliegue.
8. **Row-Level Security se pospone.** Mientras una base tenga una sola Cuenta Cliente, el filtro y el interceptor bastan. Se construye antes de que una base tenga empresas de más de una Cuenta Cliente, es decir, al abrir la oferta SaaS.
9. **Base dedicada a futuro.** Las llaves son Guid y toda fila de empresa lleva su `TenantId`. Con eso, mover un cliente a su propia base es copiar sus filas, sin choques de llaves. El catálogo de tenants con cadena de conexión por empresa **no se construye ahora**: se diseña cuando exista el primer caso real.
10. **Convenciones de entidades** (precedente 9.2, confirmado):
    - `DanmaobTms.Domain.Common.Entity`: clase base abstracta con `Guid Id { get; }`, asignado en su constructor con `Guid.NewGuid()`, para que la entidad tenga identidad antes de guardarse.
    - `DanmaobTms.Domain.Common.ITenantOwned`: interfaz con `Guid TenantId { get; }`, no nulable. Activa el filtro.
    - `DanmaobTms.Domain.Common.TenantOwnedEntity`: clase base abstracta, `Entity` más `ITenantOwned`. Su constructor recibe el `tenantId` y lanza `ArgumentException` si es `Guid.Empty`. Así toda entidad de empresa queda aislada por construcción (criterio de TS-02-1).
    - Cada entidad tiene un constructor público con validación (`ArgumentException`) y un constructor protegido sin parámetros para EF. No tiene `set` públicos ni métodos estáticos `Create()`.
    - La clase base no lleva auditoría ni baja lógica. Cada una se decide en su propio elemento.

## Alternativas consideradas

- **Una base por empresa desde el inicio.** Se descarta por ahora: multiplica migraciones, respaldos y costo para un solo cliente. El punto 9 deja la puerta abierta.
- **Un esquema por empresa.** Se descarta: tiene los mismos costos y complica EF Core.
- **Filtrar a mano en cada consulta.** Se descarta: un solo olvido expone datos de otra empresa.
- **Row-Level Security desde la primera entrega.** Se pospone: agrega `SESSION_CONTEXT` en cada conexión, políticas en las migraciones y otro lugar donde equivocarse, sin beneficio mientras la base tenga una sola cuenta.
- **Asignar el `TenantId` en el interceptor y no en el constructor.** Se descarta: la entidad existiría sin empresa hasta guardarse, y el criterio de TS-02-1 pide rechazarla al construirla.

## Consecuencias

- Toda operación de empresa necesita una empresa activa. Los procesos en segundo plano (por ejemplo, alertas de vencimiento) deberán fijarla explícitamente.
- Una entidad de empresa no puede crearse sin empresa. Las pruebas deberán construir sus entidades con un `TenantId` real.
- `Guid.NewGuid()` fragmenta algo el índice agrupado en SQL Server. Es irrelevante a la escala del release 1; si llega a importar, se cambia el generador sin cambiar el modelo.
- Abrir la oferta SaaS exige antes construir Row-Level Security (punto 8).

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-02-2), con Row-Level Security pospuesta hasta que una base tenga más de una Cuenta Cliente, tablas en `dbo` y `Guid.NewGuid()` en el constructor |
| 2 dic 2026 | Punto 2: la prueba de aislamiento entre dos empresas llegó con TS-02-3, no con TS-02-2 |
| 12 dic 2026 | Punto 5: el alta de una empresa desde la plataforma fija de forma explícita la empresa nueva como activa, solo para su guardado (US-03-2) |
