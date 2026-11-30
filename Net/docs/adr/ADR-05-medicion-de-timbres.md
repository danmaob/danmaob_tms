# ADR-05: Medición de timbres consumidos

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-11-1

## Contexto

Al primer cliente se le cobran cada mes los timbres que consume, así que la medición se construye desde la primera entrega (5, 6.2). Después debe servir a las cuotas del SaaS (5.4 y 5.5), sin rediseño. El RFP 14 pide poder consultar los timbres consumidos en el mes para cobrarlos.

Reglas que ya están decididas:

- Un timbre se cuenta solo con el resultado `Stamped` de DANMAOB_CFDI, una vez por operación (3.3; 5.4).
- Se descuenta solo cuando la operación con el tercero fue exitosa, y nunca dos veces (5.5.6).
- El periodo es el mes calendario en hora de México (5.5.1).
- Si otras operaciones consumen timbre, como la cancelación, está pendiente de TK-14-7.

**Hechos del componente:**

- `ICfdiStamper` devuelve `Stamped`, `Rejected`, `AlreadyStamped`, `AccountError`, `ServiceError` o `Unknown`.
- Ante `ServiceError` o `Unknown`, el TMS reintenta con los mismos bytes.
- Ante `AlreadyStamped`, la operación queda "timbrada, pendiente de recuperar" y se recupera a mano.

Cada empresa tiene sus propios créditos en el panel de PAX (decisión 41).

## Decisión

1. **Un registro de consumo inmutable.** Es la tabla `StampConsumption`, que es de empresa (`ITenantOwned`). Sus columnas:

   | Columna | Contenido |
   | --- | --- |
   | `TenantId` | La empresa que consumió el timbre |
   | `OperationKind` | Tipo de operación, por ejemplo `CfdiStamp` o, si TK-14-7 lo confirma, `CfdiCancel` |
   | `OperationId` | Id de la operación del TMS (el comprobante o la cancelación) |
   | `Uuid` | Folio fiscal del timbre |
   | `OccurredAtUtc` | Momento en que se registró el consumo |
   | `Period` | Mes en hora de México, `AAAAMM` |

   Las filas no se editan ni se borran. Un índice único sobre `(TenantId, OperationKind, OperationId)` hace imposible contar dos veces la misma operación, aunque haya reintentos.
2. **La fila se registra en la misma transacción** que guarda el XML timbrado y cambia el estado del comprobante. Nunca hay un timbre contado sin su comprobante guardado, ni al revés.
3. **Qué cuenta:**
   - `Stamped` crea una fila de `CfdiStamp`. Eso incluye cualquier CFDI que el TMS timbre: ingreso con Carta Porte, egreso, pagos y retenciones.
   - `Rejected`, `AccountError`, `ServiceError` y `Unknown` no crean fila.
   - **Recuperación después de `AlreadyStamped`:** ese resultado significa que PAX ya timbró en un intento anterior y que el crédito ya se gastó. Cuando se recupera a mano el XML con su UUID, se registra el consumo de esa operación como `CfdiStamp`. El índice único sigue impidiendo contarla dos veces. Lo que se cuenta es el timbrado confirmado, no solo la respuesta `Stamped`; esta precisión de 3.3 y 5.4 queda pendiente de registrarse en las instrucciones del Project.
   - **Si la cancelación consume timbre es un parámetro de configuración**, apagado hasta que TK-14-7 confirme con PAX. Cuando esté encendido, cada cancelación aceptada crea una fila `CfdiCancel`. No se supone nada sobre PAX.
4. **El periodo** se calcula con `TimeProvider` y la zona `America/Mexico_City`, y se guarda en la fila. Así las consultas por mes no dependen de cálculos posteriores.
5. **Consulta para el cobro en la primera entrega.** El área de plataforma muestra, por cuenta, empresa y mes, el total y el detalle (UUID, tipo y fecha), con exportación a CSV y el permiso `Platform.Consumption.Read`. La vista para el propio cliente llega con las cuotas.
6. **Cuotas a futuro.** El mismo registro alimenta el conteo por periodo contra la cuota (5.5), sin cambiar la tabla. Los avisos al 80 % y al 100 % y el bloqueo no se construyen ahora (6.3).
7. **Conciliación.** El panel de PAX lleva sus propios créditos por empresa. Compararlo con este registro es una tarea mensual de Luis, fuera del sistema.

## Alternativas consideradas

- **Un contador por empresa y mes.** Se descarta: no deja rastro de qué operación se contó, tiene condiciones de carrera y no puede demostrar que nada se contó dos veces.
- **Contar los comprobantes en estado "timbrado".** Se descarta: el conteo cambiaría con el ciclo de vida del comprobante (cancelaciones, recuperaciones manuales) y no admite otros tipos de operación.
- **Depender del panel de PAX.** Se descarta: es externo, no garantiza un corte por mes en hora de México y cuenta con sus propias reglas.
- **Contar solo la respuesta `Stamped`, sin la recuperación.** Se descarta: un timbre gastado en un intento con respuesta `Unknown` o `ServiceError` nunca se cobraría.

## Consecuencias

- Cobrar es una consulta, no un cálculo a mano, y cada timbre cobrado tiene su UUID.
- Las pruebas pueden demostrar con dobles de `ICfdiStamper` que un reintento después de `ServiceError` cuenta una sola vez.
- Construirlo depende de E11 (facturación), así que llega en el entregable 3. Este ADR fija el diseño desde ahora.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-11-1), con la recuperación después de `AlreadyStamped` contada como consumo y la consulta del cobro en el área de plataforma |
