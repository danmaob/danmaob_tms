# ADR-04: Identidad mínima de plataforma (Super Admin)

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-03-1

## Contexto

DANMAOB opera el Control Plane; el cliente nunca entra ahí (4.1; RFP 3). En la primera entrega solo se construye una administración mínima de plataforma, con pantalla: alta de Cuenta Cliente, de empresa y de su primer administrador (6.2; decisión 20).

El Super Admin puede tocar todas las cuentas, así que su identidad es la de mayor riesgo del producto.

Precedentes de TISAX (9.2) que aquí se confirman o se ajustan:

- tabla propia, sin tenant, con login propio y sin refresh token;
- permisos `Platform.*` válidos solo con un token de plataforma;
- token solo en la memoria del navegador;
- auditoría de plataforma con endpoint propio y exportación a CSV.

El ADR-03 define los tokens de los usuarios de empresa.

## Decisión

1. **Tabla propia `PlatformAdmin`**, sin `TenantId` ni `CustomerAccountId`, fuera del filtro de tenant. El correo es único entre los Super Admin. Es un ámbito separado de los usuarios de empresa, así que la misma persona podría tener las dos identidades con el mismo correo.
2. **Login propio** en `/api/v1/platform/auth/login`.
   - Emite un JWT con una audiencia distinta a la de los usuarios de empresa, sin `tenant_id`. Dura 30 minutos y **no tiene refresh token**: al caducar, o al recargar la página, se vuelve a iniciar sesión (precedente confirmado).
   - En la web, el token vive solo en memoria, dentro del área de plataforma, que es una ruta propia de la misma app (9.1).
3. **Los tokens no se intercambian.** Los endpoints `/api/v1/platform/...` solo aceptan la audiencia de plataforma, y los de empresa solo aceptan la de empresa. Lo comprueba una prueba automatizada en cada lado.
4. **Permisos `Platform.*`** (precedente confirmado). Cada endpoint de plataforma exige su permiso: por ejemplo `Platform.Accounts.Manage`, `Platform.Tenants.Manage` y `Platform.Audit.Read`. En la primera entrega, todo Super Admin tiene todos esos permisos y no hay roles configurables. Revisar el permiso desde ahora permite agregar roles después sin cambiar los endpoints.
5. **Alcance en la primera entrega:**
   - alta, activación y desactivación de cuentas y empresas;
   - alta del primer administrador de una empresa;
   - reactivar o restablecer el acceso de ese administrador.

   El Super Admin **no opera dentro de una empresa**: no ve viajes, catálogos ni facturas. No hay suplantación de usuarios.
6. **Primer Super Admin.** No hay registro ni endpoint para crearlo. Se crea con un comando de una sola vez que ejecuta Luis en un paso: pide el correo y la contraseña con `read -s` y se niega si ya existe un Super Admin activo. Se repite en cada ambiente: local, Staging y producción.
7. **Seguridad:**
   - Mismo `PasswordHasher` del ADR-03, con un mínimo de 16 caracteres.
   - Bloqueo de 15 minutos después de 5 intentos fallidos, y límite de solicitudes por IP.
   - Un Super Admin no puede desactivarse a sí mismo, y siempre queda al menos uno activo.
   - Cada solicitud revisa que siga activo.
   - El segundo factor (TOTP) se pospone: se construye antes de abrir la oferta SaaS. No está en el backlog del release 1.
8. **Auditoría de plataforma** (precedente confirmado). Cada operación queda registrada con quién, cuándo, la entidad, la operación y el estado anterior y posterior. Va en una tabla separada de la auditoría de empresa, con su propio endpoint y exportación a CSV. También se registran inicios de sesión y bloqueos.

## Alternativas consideradas

- **Super Admin como un usuario de empresa con un rol especial.** Se descarta: mezcla el Control Plane con el tenant (4.1) y obliga a excepciones en el filtro de tenant.
- **Refresh token también para el Super Admin.** Se descarta: alarga la exposición del token más poderoso, y las tareas de plataforma son esporádicas.
- **Una app aparte para la plataforma.** Se descarta: 9.1 pide una sola app con el área de plataforma en su propia ruta.
- **Crear el primer Super Admin al arrancar, con variables de entorno.** Se descarta: deja la contraseña en la configuración del servidor más tiempo del necesario.
- **Segundo factor desde la primera entrega.** Se pospone: en la instancia privada bastan la contraseña de 16 caracteres, el bloqueo y la auditoría.

## Consecuencias

- Hay dos esquemas de tokens con audiencias distintas, y pruebas que confirman que no se mezclan.
- El Super Admin inicia sesión con más frecuencia. Es intencional.
- Cada ambiente necesita un paso de Luis, con `read -s`, para crear su primer Super Admin.
- Abrir la oferta SaaS exige antes el segundo factor del Super Admin.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-03-1), con el segundo factor pospuesto hasta antes de la oferta SaaS, token de 30 minutos sin refresh y primer Super Admin creado en un paso de Luis |
| 12 dic 2026 | US-03-2: los permisos `Platform.Tenants.Manage` (alta de empresa) y `Platform.Audit.Read` (auditoría de plataforma) se revisan con el atributo `RequirePlatformPermission`, que solo acepta el token de plataforma. La auditoría de plataforma vive en la tabla `PlatformAuditEntries`, con su consulta en `GET /api/v1/platform/audit` (las 500 más recientes) y su exportación en `GET /api/v1/platform/audit/csv`. Los inicios de sesión y los bloqueos siguen en `PlatformSecurityEvents`. Los registros de auditoría de la empresa que crea el alta quedan como del sistema; el Super Admin que la hizo queda en la auditoría de plataforma |
