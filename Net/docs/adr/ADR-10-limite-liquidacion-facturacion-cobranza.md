# ADR-10: Límite entre liquidación, facturación y cobranza

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-10-1

## Contexto

Tres módulos tocan el dinero de un viaje: la liquidación del operador (lo que se le paga), la facturación (lo que se le cobra al cliente) y la cobranza (lo que el cliente debe y paga). Sin un límite claro aparecen tres riesgos: cobrar dos veces un mismo importe, gastos del viaje que nunca se refacturan al cliente y liquidaciones que cambian cuando el cliente paga.

Restricciones que ya aplican:

- La cuenta por cobrar registra su origen desde el inicio (decisión 26).
- Las notas de crédito y de cargo y los complementos de pago entran al release 1 (decisión 17 y decisiones de octubre de 2026).
- Contabilidad y DIOT quedan fuera (3.3).

## Decisión

1. **Dónde nace cada importe:**

   | Importe | Nace en |
   | --- | --- |
   | Precio del servicio | La orden, con su tarifa y sus cargos adicionales (ADR-07) |
   | Lo que se le cobra al cliente | La factura, emitida desde las órdenes y los viajes |
   | Lo que el cliente debe | La cuenta por cobrar, que solo nace de facturas |
   | Lo que se le paga al operador | La liquidación, desde sus viajes, anticipos y gastos (ADR-09) |
   | El costo del viaje | Los gastos del viaje (E12) |

2. **La cuenta por cobrar solo nace de facturas**, del sistema o emitidas por fuera. No hay cuentas por cobrar manuales sin documento.
3. **Importes bloqueados al facturar.** Al facturarse una orden, sus importes ya no se editan. Cualquier cambio posterior va por nota de crédito o de cargo, relacionada con la factura.
4. **Gastos repercutibles al cliente.** Un gasto del viaje marcado como repercutible se propone como cargo; nunca se factura solo.
   - Con la confirmación de un usuario con permiso, se agrega a la orden como cargo adicional o, si la orden ya está facturada, se emite como nota de cargo.
   - El gasto sigue contando en la liquidación del operador que lo pagó: repercutirlo al cliente no se lo descuenta al operador.
5. **La liquidación no depende del cobro.** Cobrar, cobrar tarde o no cobrar no modifica una liquidación (ADR-09).
6. **Un importe se cobra una sola vez.** Una orden o un cargo adicional facturado queda ligado a su factura y no puede entrar en otra. Un gasto repercutido queda ligado a su cargo o a su nota.

## Alternativas consideradas

- **Cuentas por cobrar manuales además de las facturas.** Se descarta: abren la puerta a importes sin respaldo fiscal y a dobles cobros.
- **Refacturar automáticamente todo gasto repercutible.** Se descarta: sin confirmación, un error de captura llega al cliente como cobro.
- **Liquidar al operador conforme cobra el cliente.** Se descarta: liga al operador con la cartera y vuelve inestable la liquidación.

## Consecuencias

- Se agrega US-12-7 "Gastos repercutibles al cliente" (3 SP) y su captura en las pantallas de gastos (US-12-6).
- US-10-1 restringe el origen de la cuenta por cobrar a facturas.
- US-08-1 bloquea los importes de una orden facturada.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-10-1) |
| 30 nov 2026 | Redactado de nuevo como archivo a partir de lo aprobado en el chat, para revisión de Luis antes de entrar al repositorio |
