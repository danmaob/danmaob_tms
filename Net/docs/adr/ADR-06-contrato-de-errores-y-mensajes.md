# ADR-06: Contrato de errores, mensajes y versionado de la API

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** TS-01-3
**Precedente:** ADR-08 de DANMAOB_ERP, que se adopta con los ajustes que se indican.

## Contexto

La web y, en R2, la app móvil deben interpretar los errores de la API de la misma forma (4.4). Ningún texto de interfaz va incrustado en el código, incluidos los mensajes para los códigos de DANMAOB_CFDI (9.1; 3.3). Ningún error debe exponer detalles internos (16).

El criterio de TS-01-3 pide tres cosas:

- un endpoint de salud bajo la versión 1;
- errores con formato uniforme;
- que la API no arranque si falta una variable requerida, y que diga cuál falta sin mostrar valores.

DANMAOB_ERP ya resolvió esto en su ADR-08, y el TMS reutiliza sus convenciones (sección 3).

## Decisión

1. **Contrato de error.**
   - Toda respuesta de error usa `ProblemDetails` (RFC 9457, `application/problem+json`) con `status`, `code`, `title` y `traceId`. Los errores de validación agregan `errors`, con los mensajes de cada campo.
   - `code` es el contrato público, estable y en inglés. `title` es el mensaje para la persona, ya traducido.
   - Un error propio de un caso lleva su propio `code`, y su `title` sale de una clave `Errors.*` del diccionario. Un 403 o un 404 de empresa nunca revela si el recurso existe en otra empresa.

   | Situación | HTTP | `code` | Log |
   | --- | --- | --- | --- |
   | Datos inválidos o regla de negocio | 422 | `validation_failed` | Informativo |
   | Un dato con regla propia no la cumple | 400 | código del caso: `invalid_password` e `invalid_reset_token` (US-02-2); `invalid_role_name` y `unknown_permission` (US-04-2); `invalid_legal_name`, `invalid_tax_regime`, `invalid_postal_code` e `invalid_time_zone` (US-04-1); `invalid_branch_name`, `invalid_address` e `invalid_series` (US-04-5), que también usa `invalid_postal_code` para el código postal de expedición; `invalid_rfc`, `invalid_email` e `invalid_administrator_name` (US-03-2), que también usa `invalid_legal_name`, `invalid_postal_code` e `invalid_series`; `invalid_user_name` y `unknown_role` (US-04-3), que también usa `invalid_email`; `invalid_audit_filter`, `invalid_date_range` e `invalid_page` (US-05-1); `invalid_cfdi_use`, `invalid_foreign_data`, `invalid_credit_days`, `invalid_contact_name`, `invalid_phone`, `invalid_address_name` e `invalid_customer_filter` (US-06-1), que también usa `invalid_rfc`, `invalid_legal_name`, `invalid_tax_regime`, `invalid_postal_code`, `invalid_address`, `invalid_email` e `invalid_page`; `invalid_route_name`, `invalid_route_place`, `invalid_route_distance`, `invalid_route_travel_time`, `invalid_route_stop`, `too_many_route_stops`, `invalid_max_stops` e `invalid_route_filter` (US-06-4), que también usa `invalid_page`; `invalid_economic_number`, `invalid_unit_description`, `invalid_permit_type`, `invalid_permit_number`, `invalid_vehicle_configuration`, `invalid_vehicle_weight`, `invalid_plate`, `invalid_model_year`, `invalid_liability_insurance`, `invalid_environmental_insurance`, `invalid_lessor`, `invalid_document_type`, `invalid_document_number`, `invalid_document_issuer`, `invalid_document_dates` e `invalid_unit_filter` (US-06-6), que también usa `invalid_page` | Informativo |
   | Correo o contraseña incorrectos (ADR-03 y ADR-04) | 401 | `invalid_credentials` | Advertencia |
   | Sin sesión o token inválido (ADR-03) | 401 | `unauthorized` | Advertencia |
   | Sin empresa activa resuelta (ADR-02) | 401 | `tenant_not_resolved` | Advertencia |
   | Sin permiso para la acción | 403 | `forbidden` | Advertencia |
   | Escritura en datos de otra empresa | 403 | `cross_tenant_write` | Advertencia, solo en el log por ahora; el registro como evento de seguridad queda pendiente |
   | Ruta inexistente o recurso que no existe en la empresa activa | 404 | `not_found` | — |
   | Método no permitido | 405 | `method_not_allowed` | — |
   | La acción choca con el estado actual | 409 | código del caso: `company_selection_required` (ADR-03); `role_name_taken`, `role_in_use` y `system_role` (US-04-2); `branch_name_taken`, `series_taken` y `main_branch` (US-04-5); `rfc_taken` y `email_taken` (US-03-2); `self_deactivation` y `last_administrator` (US-04-3), que también usa `email_taken`; `customer_rfc_taken` (US-06-1); `route_name_taken` (US-06-4); `economic_number_taken` (US-06-6) | Informativo |
   | Demasiadas solicitudes al iniciar sesión | 429 | `too_many_requests` | Advertencia |
   | Error no controlado | 500 | `internal_error` | Error, con la excepción completa |

2. **Seguridad de los errores.**
   - El 500 nunca incluye el mensaje, el tipo ni la traza de la excepción, en ningún ambiente. Los mensajes internos del lector de JSON se suprimen.
   - El texto de `cross_tenant_write` no revela que el registro existe en otra empresa.
   - Los logs van en inglés y nunca contienen cuerpos de solicitud, contraseñas, tokens ni datos fiscales.
3. **Quién traduce.**
   - La API traduce sus mensajes (errores y validaciones) al idioma de cada solicitud.
   - Cada cliente traduce su propia interfaz.
   - Domain y Application nunca escriben textos: sus excepciones llevan claves de mensaje, y la traducción ocurre solo en la frontera de la API.
   - Los mensajes para los códigos de DANMAOB_CFDI son entradas del diccionario con el prefijo `Cfdi.*` (TS-09-3 y TS-09-7).
4. **Diccionarios** (los construye TS-01-11).
   - Hay un archivo JSON plano por idioma (`es.json`), con claves con prefijo por área: `Errors.*`, `Validation.*`, `Cfdi.*`, y cada módulo agrega el suyo.
   - Los archivos se publican junto a la API, en `Localization/` (configurable con `Localization:Path`), y **no se embeben en el ensamblado**.
   - Al editar un archivo, la API lo vuelve a cargar sola. Si el archivo editado no es válido, conserva la versión anterior y registra el error.
   - La API no arranca si falta el diccionario del idioma por defecto.
   - Respaldo: idioma de la solicitud, después el idioma por defecto, después la clave misma, con una advertencia en el log. Nunca se lanza una excepción por una clave faltante.
   - Configuración: `Localization:DefaultCulture` (`es`) y `Localization:SupportedCultures` (solo `es` en el release 1).
5. **Implementación.**
   - `JsonStringLocalizer` implementa `IStringLocalizer`, vive en Infrastructure y sustituye el registro del localizador estándar (TS-01-11). Lee los diccionarios de `JsonMessageDictionary`, que los vuelve a cargar al editarse.
   - Mientras tanto, TS-01-3 registra como `IStringLocalizer` el localizador estándar de ASP.NET Core, que devuelve la clave misma como texto. Es la misma regla de respaldo del punto 4, y TS-01-11 solo reemplaza ese registro.
   - Los atributos de validación declaran una clave del diccionario como `ErrorMessage`.
   - Los mensajes de conversión y de valores faltantes de ASP.NET Core se reemplazan por `Validation.InvalidValue` y `Validation.Required`. Se desactiva la obligatoriedad implícita de las propiedades no anulables: cada campo obligatorio declara su `Required`.
   - `Accept-Language` solo cambia el idioma de los mensajes. La cultura de números y fechas de la API es invariante. `UseRequestLocalization` va antes de cualquier otro middleware, con la cultura invariante y los idiomas de `Localization:SupportedCultures` (`DanmaobTms.Api.Localization.RequestCultures`).
   - Toda clave de mensaje es una constante en una clase `*MessageKeys` (por ejemplo, `ErrorMessageKeys`); así la prueba de claves completas encuentra todas las que usa el código.
6. **Versionado y salud.**
   - Todas las rutas usan la constante `DanmaobTms.Api.Routing.ApiRoutes.V1` (`api/v1`).
   - La salud está en `/api/v1/health`, con los health checks que ya trae ASP.NET Core. Responde sin autenticación y sin datos internos.
7. **Configuración al arrancar.**
   - Cada grupo de configuración es una clase de opciones validada al inicio (`IValidateOptions<T>` y `ValidateOnStart`).
   - Si falta una variable requerida, la API no arranca, y su mensaje nombra la variable con la sintaxis de variable de entorno (por ejemplo, `ConnectionStrings__DanmaobTms`), nunca su valor.
   - La primera variable requerida es `ConnectionStrings__DanmaobTms`, aunque la base se use hasta TS-02-2.

## Alternativas consideradas

- **Solo códigos en la API, con traducción en cada cliente.** Se descarta: duplica los diccionarios entre la web y la app, y se aparta de la convención del ERP.
- **`.resx` o JSON embebidos.** Se descartan: cambiar un texto exigiría recompilar y volver a publicar.
- **Mensajes en la base, editables desde la plataforma.** Se pospone: es la evolución natural para el SaaS y solo cambia el origen detrás de `IStringLocalizer`.
- **Salud fuera de la versión (`/health`, como en el ERP).** Se descarta: el criterio de TS-01-3 la pide bajo la versión 1.
- **FluentValidation.** Se descarta, para no sumar dependencias.

## Consecuencias

- Hay un solo formato de error para todos los clientes, y los textos se pueden editar en producción sin publicar.
- Toda clave nueva debe existir en `es.json`; una prueba falla si falta (TS-01-11).
- Para correr la API en local hay que pasar la cadena de conexión en el comando.
- Con varias instancias de la API en la nube, los diccionarios deben vivir en un lugar compartido. Se resuelve en SP-07-1.
- Se agrega al backlog TS-01-11 "Diccionarios de mensajes del backend" (3 SP), justo después de TS-01-3.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (TS-01-3), a partir del ADR-08 de DANMAOB_ERP, con el localizador JSON en el elemento nuevo TS-01-11 y los códigos `unauthorized` y `forbidden` |
| 30 nov 2026 | TS-01-11: el localizador JSON sustituye el registro estándar en lugar de usar `Replace`; se documentan `UseRequestLocalization` y las clases `*MessageKeys` |
| 10 dic 2026 | US-04-2: se registran los códigos propios ya en uso (400, 401, 409 y 429) y los de la administración de roles. El 403 `forbidden` se construye con la autorización por permiso. La validación general con 422 `validation_failed` sigue pendiente: los errores de un dato concreto usan 400 con su propio código |
| 11 dic 2026 | US-04-1: se registran los códigos 400 de los datos de la empresa (razón social, régimen fiscal, código postal fiscal y zona horaria) |
| 12 dic 2026 | US-04-5: se registran los códigos de las sucursales: 400 por nombre, domicilio o serie inválidos, y 409 por nombre ocupado, serie ocupada o baja de la Matriz. El código postal de expedición usa `invalid_postal_code`, cuyo mensaje deja de decir «fiscal» |
| 12 dic 2026 | US-03-2: se registran los códigos del alta de una empresa desde la plataforma: 400 por RFC, correo o nombre del administrador inválidos, y 409 por RFC de una empresa activa o correo ya registrados |
| 14 dic 2026 | US-04-3: se registran los códigos de los usuarios de la empresa: 400 por nombre de usuario inválido o rol que no existe en la empresa, y 409 por desactivarse a sí mismo o dejar a la empresa sin un Administrador activo. Se construye el 403 `cross_tenant_write`: la barrera de escritura lanza `ForeignTenantWriteException` y su manejador responde 403. Por decisión de Luis, por ahora solo queda en el log, sin registrarse como evento de seguridad |
| 14 dic 2026 | US-05-1: se registran los códigos de la consulta de la auditoría de la empresa y de sus eventos de seguridad: 400 `invalid_audit_filter` por un filtro que no se puede leer (una fecha, un usuario, una operación o un tipo de evento inválidos), 400 `invalid_date_range` si la fecha final es anterior a la inicial y 400 `invalid_page` si la página es menor que 1 o el tamaño de página no está entre 1 y 500 |
| 15 dic 2026 | US-06-1: se registran los códigos del catálogo de clientes. 400 por un uso del CFDI, unos datos de cliente extranjero, un plazo de crédito, un nombre de contacto, un teléfono o un nombre de domicilio inválidos, y por un filtro de la lista de clientes que no se puede leer (`invalid_customer_filter`); 409 `customer_rfc_taken` si otro cliente activo de la empresa tiene el mismo RFC (los RFC genéricos `XEXX010101000` y `XAXX010101000` se pueden repetir). También usa los códigos existentes del RFC, la razón social, el régimen fiscal, el código postal, el domicilio, el correo y la página |
| 16 dic 2026 | US-06-4: se registran los códigos del catálogo de rutas. 400 por un nombre de ruta, un origen o destino, una distancia, un tiempo de traslado o una parada inválidos, por más paradas que el máximo de la empresa (`too_many_route_stops`), por un máximo de paradas fuera de 1 a 200 (`invalid_max_stops`) y por un filtro de la lista de rutas que no se puede leer (`invalid_route_filter`); 409 `route_name_taken` si otra ruta activa de la empresa tiene el mismo nombre. También usa el código existente de la página |
| 18 dic 2026 | US-06-6: se registran los códigos del catálogo de unidades motrices y de sus documentos con vigencia. 400 por cada dato inválido de la unidad (número económico, marca o modelo, tipo y número de permiso SICT, configuración vehicular, peso, placa, año del modelo, seguros de responsabilidad civil y de medio ambiente, y datos del arrendador), por un documento que no aplica a la unidad o con número, emisor o fechas inválidos, y por un filtro de la lista de unidades que no se puede leer (`invalid_unit_filter`); 409 `economic_number_taken` si otra unidad activa de la empresa tiene el mismo número económico. También usa el código existente de la página |
