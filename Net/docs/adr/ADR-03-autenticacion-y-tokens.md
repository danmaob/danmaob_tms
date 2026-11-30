# ADR-03: Autenticación, sesiones y tokens

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-02-3

## Contexto

- La API REST versionada es el único contrato para la web y, en R2, para la app móvil de operadores. Debe servir a las dos sin cambiar (4.4; RFP 8.8 y 13).
- En SaaS, la web y la API viven en orígenes distintos (CORS, 9.1).
- **ADR-01:** el usuario entra con correo único y contraseña, y cada solicitud opera en una sola empresa activa.
- **ADR-02:** la empresa activa se entrega por solicitud con `ICurrentTenant`, sin valor por omisión.
- **RFP 8.4:** pide sesiones seguras y registro de eventos de seguridad.
- **Precedentes de TISAX (9.2) que aquí se confirman o se ajustan:** desactivar a un usuario revoca sus refresh tokens; el refresh revisa que el usuario siga activo; el estado se revisa en cada solicitud; el administrador no puede desactivarse a sí mismo.
- La identidad del Super Admin va en el ADR-04, y la de los operadores en un ADR propio antes de R2.

## Decisión

1. **Autenticación propia del producto, con dos tokens:**
   - **Access token:** un JWT firmado (HS256) que dura 15 minutos. Lleva el usuario, su cuenta y la **empresa activa** (`tenant_id`). La llave de firma viene de una variable de entorno y se valida al arrancar.
   - **Refresh token:** un valor opaco y aleatorio. En la base solo se guarda su hash, ligado al usuario, a la empresa y al tipo de cliente. **Rota en cada uso.** Si alguien reutiliza uno ya rotado, se revoca toda su familia, porque es señal de robo. Caduca a los 7 días, sin extenderse.
2. **Dónde vive cada token:**
   - **Web:** el access token solo en memoria. El refresh token va en una cookie `HttpOnly`, `Secure`, `SameSite=Strict`, limitada a la ruta `/api/v1/auth`. JavaScript nunca lo ve. Esto exige que la web y la API compartan dominio, por ejemplo `app.<dominio>` y `api.<dominio>`.
   - **App móvil (R2):** usa los mismos endpoints. El refresh token llega en el cuerpo de la respuesta y la app lo guarda en el almacenamiento seguro del teléfono. El contrato es el mismo; solo cambia cómo viaja el refresh token, según el tipo de cliente.
3. **Empresa activa.** Se elige al iniciar sesión; en la primera entrega es el único acceso del usuario. Para cambiarla después (Premium) bastará un endpoint que emita tokens para otro de sus accesos, sin tocar el contrato. La empresa nunca viaja en un encabezado que el cliente pueda cambiar.
4. **Revisión en cada solicitud** (precedente confirmado). Además de validar el JWT, se revisa que sigan activos el usuario, su acceso a la empresa, la empresa y la cuenta. Si alguno está desactivado, se responde 401 aunque el token no haya caducado.
5. **Revocación:**
   - Desactivar al usuario, un acceso, una empresa o una cuenta revoca los refresh tokens afectados (precedente confirmado). El refresh vuelve a revisar todo lo del punto 4.
   - Cerrar sesión revoca la familia del refresh token.
6. **Contraseñas:**
   - Se guardan con el `PasswordHasher` de `Microsoft.Extensions.Identity.Core`, sin adoptar el resto de ASP.NET Core Identity.
   - Mínimo 12 caracteres y máximo 128, sin reglas de composición forzadas.
   - Después de 5 intentos fallidos, la cuenta se bloquea 15 minutos. Además hay un límite de solicitudes por IP en el login, con el limitador que ya trae ASP.NET Core.
   - El restablecimiento de contraseña es por correo de sistema (TS-01-6), con un token de un solo uso que caduca en 30 minutos y se guarda como hash.
7. **Eventos de seguridad auditados:** inicio de sesión correcto y fallido, bloqueo, reutilización de un refresh token, cierre de sesión, restablecimiento y cambio de contraseña. Nunca se registran contraseñas ni tokens (9.1).
8. **Regla de negocio confirmada:** el administrador de una empresa no puede desactivarse a sí mismo. Se implementa en E04.
9. **Configuración por ambiente:** duraciones, límites de intentos y llave de firma. Ningún valor va fijo en el código.

## Alternativas consideradas

- **ASP.NET Core Identity completo con sus endpoints.** Se descarta: impone su propio modelo de usuarios y tablas, que choca con el del ADR-01 (usuario de la cuenta, correo único global, acceso por empresa). Solo se usa su `PasswordHasher`.
- **Un proveedor externo** (Cognito, Auth0, Entra ID). Se descarta: tiene costo por usuario, acopla el producto a un proveedor (4.6), complica la empresa activa y el desarrollo local, y no se necesita a esta escala.
- **Servidor OpenID Connect propio** (OpenIddict, Duende). Se descarta: es mucha complejidad para un solo cliente de primera mano, y Duende tiene costo de licencia.
- **Solo cookie de sesión, sin tokens.** Se descarta: no sirve para la app móvil y obligaría a otro esquema en R2.
- **Refresh token en `localStorage` en la web.** Se descarta: queda expuesto a cualquier XSS.
- **Empresa activa en un encabezado por solicitud.** Se descarta: el cliente podría cambiarla, y de todos modos habría que validar el acceso en cada solicitud.

## Consecuencias

- La web nunca guarda un token en el navegador. Al recargar la página, recupera la sesión con la cookie, sin pedir de nuevo la contraseña.
- **La infraestructura queda condicionada:** web y API deben compartir dominio, tanto en la instancia privada como en SaaS. SP-07-1 lo toma como requisito. En desarrollo local se cumple con `localhost` y el proxy de Vite.
- Cada solicitud hace una consulta más para revisar los estados. Es aceptable a esta escala; si llega a pesar, se agrega una caché corta sin cambiar el contrato.
- **Paquetes nuevos:** `Microsoft.AspNetCore.Authentication.JwtBearer` y `Microsoft.Extensions.Identity.Core`, en la misma versión 10.0.x que el resto. Se confirman con un paso de Luis al construirlos.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-02-3), con refresh token en cookie para la web, duraciones de 15 minutos y 7 días, contraseñas de 12 caracteres y bloqueo tras 5 intentos |
