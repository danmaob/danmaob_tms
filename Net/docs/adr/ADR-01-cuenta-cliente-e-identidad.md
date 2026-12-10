# ADR-01: Cuenta Cliente, identidad de usuarios y acceso por empresa

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-02-1

## Contexto

DANMAOB_TMS se diseña pensando primero en Premium, que es multiempresa: una Cuenta Cliente agrupa una o más empresas. Cada empresa es un tenant, con un RFC y su información aislada (instrucciones 4.1 y 4.2; RFP 16). La dirección que aprobó Luis es esta: el usuario pertenece a la cuenta, puede tener acceso a una o varias de sus empresas y sus roles se asignan por empresa.

En la primera entrega no se habilitan el acceso a varias empresas ni el cambio de empresa activa (decisión 21). Aun así, el modelo debe conservarlos en la identidad y en la base, para no migrar datos reales cuando se retome multiempresa.

El precedente de DANMAOB_TISAX no aplica: allá el usuario pertenece a una sola empresa y el correo es único por empresa. Con ese modelo, una persona con acceso a dos empresas necesitaría dos usuarios y dos contraseñas.

## Decisión

1. **Modelo de identidad.** Los nombres de tipo están en inglés, como el resto del código:

   | Concepto | Tipo | Pertenece a | ¿Lleva TenantId? |
   | --- | --- | --- | --- |
   | Cuenta Cliente | `CustomerAccount` | La plataforma | No |
   | Empresa (tenant) | `Tenant` | Una sola Cuenta Cliente, sin cambiarla nunca | No (es el tenant) |
   | Usuario de oficina | `User` | Una sola Cuenta Cliente | No |
   | Acceso de un usuario a una empresa | `TenantMembership` | Usuario y empresa de la misma cuenta | Sí |
   | Rol | `Role` | Una empresa (roles configurables por empresa) | Sí |
   | Rol asignado | relación acceso–rol | El acceso | Sí |
   | Permiso | código fijo `Modulo.Accion` | El producto (catálogo en código, no por empresa) | No |

2. **Invariante:** un acceso solo une un usuario y una empresa de la misma Cuenta Cliente. Se valida en el dominio y en la base.
3. **El correo del usuario es único en toda la plataforma.** El login es por correo y contraseña, sin pedir la cuenta. El usuario entra a su cuenta y, dentro de ella, a las empresas a las que tiene acceso.
4. **El RFC de una empresa es único entre las empresas activas de la plataforma:** un RFC no puede estar en dos cuentas.
5. **Cada solicitud opera en exactamente una empresa activa.** Solo se autoriza si están activos el usuario, su acceso a esa empresa, la empresa y la cuenta. Cómo viaja la empresa activa lo decide el ADR-03.
6. **Permisos.** Un usuario puede tener varios roles en una empresa; sus permisos son la unión de todos. La autorización la hace siempre el backend.
   - El catálogo de permisos vive en el código (`DanmaobTms.Domain.Authorization.Permissions`): un código fijo `Modulo.Accion` por acción, en inglés y estable, para todos los módulos del release 1. Ver, capturar, timbrar y cancelar un CFDI son permisos distintos.
   - Cada rol guarda sus permisos como renglones de `RolePermission`, de la empresa del rol.
   - Cada endpoint de empresa declara el permiso que exige. Sin ese permiso, la API responde 403 `forbidden` (ADR-06).
7. **Roles iniciales.** Al crear una empresa se crean:
   - el rol del sistema "Administrador", para que el primer administrador no quede sin permisos. Tiene siempre todos los permisos, también los que el catálogo agregue después, por lo que no guarda una lista. No se puede editar ni borrar;
   - seis roles editables, a partir de las plantillas de `DanmaobTms.Domain.Authorization.RoleTemplates`: Tráfico, Monitorista, Facturación, Cobranza, Liquidaciones y Consulta. Por omisión, los permisos sensibles (decisión 58) y los de administración de la empresa solo están en el Administrador. La excepción es la plantilla de Facturación, que puede cancelar CFDI (decisión de Luis del 9 dic 2026).

   Un rol con usuarios asignados no se puede borrar.
8. **Alcance de la primera entrega:**
   - La administración de la empresa da de alta usuarios de su propia cuenta, con un acceso a esa empresa y sus roles.
   - La administración mínima de plataforma da de alta la cuenta, la empresa y el primer administrador. La identidad del Super Admin es aparte (ADR-04).
   - No hay endpoint ni pantalla para dar acceso a una segunda empresa ni para cambiar la empresa activa. El modelo los admite; solo falta exponerlos cuando se retome Premium.
9. **Bajas:**
   - desactivar al usuario le quita el acceso a todas las empresas;
   - desactivar un acceso se lo quita solo a esa empresa;
   - desactivar una empresa o una cuenta bloquea a todos sus usuarios.

   Todas son bajas lógicas. La revocación de sesiones al desactivar se define en el ADR-03.
10. **Auditoría.** Los cambios de accesos y roles se auditan con la empresa afectada. Los cambios del usuario mismo (alta, baja, correo) se auditan con su cuenta.
11. **Fuera de este ADR:**
    - la identidad de los operadores (antes de R2);
    - un rol de administrador de la cuenta que agregue empresas (se retoma con Premium);
    - qué tablas llevan el filtro de tenant y cómo se leen los accesos antes de conocer la empresa activa (ADR-02).

## Alternativas consideradas

- **Modelo de TISAX** (usuario de una sola empresa, correo único por empresa). Se descarta: duplica usuarios y contraseñas en multiempresa y contradice la dirección aprobada.
- **Correo único solo dentro de cada cuenta.** Se descarta: el login tendría que pedir la cuenta o resolver ambigüedades, y la app móvil heredaría el mismo problema.
- **Usuario global de la plataforma que puede pertenecer a varias cuentas.** Se descarta: es más complejo, abre la puerta a fugas entre clientes y el RFP 16 dice que el usuario pertenece a la cuenta.
- **Roles por cuenta, válidos en todas sus empresas.** Se descarta: las instrucciones piden roles por empresa, y dos empresas del mismo grupo pueden organizarse distinto.
- **Omitir la Cuenta Cliente en la primera entrega.** Se descarta: obligaría a migrar datos reales al retomar multiempresa (decisión 21).

## Consecuencias

- Habilitar multiempresa después no cambia el modelo ni migra datos: agrega endpoints, pantallas y la selección de empresa activa.
- Una persona que trabaje para dos clientes distintos de DANMAOB necesitará dos correos.
- Hay una tabla más (accesos), y la lectura de los accesos al autenticarse debe hacerse en un solo lugar controlado (ADR-02).
- TS-02-1 y la épica E04 (usuarios, roles y permisos) se construyen sobre estos tipos.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-02-1), con correo único en la plataforma, RFC único entre empresas activas y rol inicial "Administrador de la empresa" |
| 10 dic 2026 | US-04-2: el rol inicial se llama "Administrador", tiene siempre todos los permisos sin guardar lista y no se edita ni se borra; se agregan el catálogo de permisos en código, las seis plantillas iniciales y la regla de no borrar un rol con usuarios asignados |
