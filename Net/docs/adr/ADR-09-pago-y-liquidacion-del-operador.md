# ADR-09: Modelo genérico de pago y liquidación del operador

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-13-1

## Contexto

La liquidación concilia los anticipos del operador contra sus gastos comprobados y calcula su pago (RFP 4.6). Los esquemas de pago varían entre transportistas, y el del primer cliente no se conoce; el levantamiento ya no bloquea el desarrollo (decisión 51).

Restricciones que ya aplican:

- La liquidación no sustituye a la nómina (RFP 4.6).
- Aprobar liquidaciones es un permiso sensible (decisión 58).
- El tratamiento fiscal y laboral de anticipos, gastos y liquidaciones está pendiente de validar con un asesor (RFP 21).
- El viaje tiene tramos, vacíos, vueltas y relevos (ADR-08).

## Decisión

1. **Esquema de pago por operador.** Cada operador tiene un esquema vigente, tomado de un catálogo de la empresa:

   | Esquema | Cálculo |
   | --- | --- |
   | Por viaje | Importe por viaje, con una tabla por ruta y un importe por omisión |
   | Por kilómetro | Importe por kilómetro × kilómetros recorridos por el operador en sus tramos |
   | Porcentaje del flete | Porcentaje del importe facturado del flete del viaje |

   Cambiar un esquema o su tabla es configuración y no requiere programar.
2. **Viajes vacíos.** Cada esquema define cómo se pagan: no se pagan, importe fijo o importe por kilómetro.
3. **Relevos.** El pago de un viaje con relevo se reparte entre sus operadores en proporción a los kilómetros de cada tramo. Ejemplo: un viaje de 800 km pagado a $2,400, con relevo a los 300 km, paga $900 al primer operador y $1,500 al segundo.
4. **Bonos y descuentos.** Conceptos configurables por empresa, capturados en la liquidación con su motivo.
5. **Conciliación.** La liquidación toma los anticipos del periodo y los gastos comprobados (decisión 57). La diferencia queda a cargo del operador o a su favor. Solo lo comprobado entra a la liquidación.
6. **Ciclo:** Borrador → Aprobada → Pagada.
   - La liquidación aprobada no se modifica; un intento queda auditado.
   - «Pagada» solo registra la fecha y la referencia del pago. El TMS no mueve dinero.
7. **Independencia del cobro.** La liquidación no cambia si el cliente paga, paga tarde o no paga (ADR-10). El porcentaje del flete se calcula sobre el importe facturado, no sobre lo cobrado.
8. **Datos de pago del operador.** Son opcionales (decisión 62). Si la empresa los usa, se protegen con permiso como el resto de sus datos personales.

## Alternativas consideradas

- **Un esquema único fijo por viaje.** Se descarta: no cubre a los transportistas que pagan por kilómetro o por porcentaje.
- **Calcular la nómina completa.** Se descarta: fuera del alcance (contabilidad y nómina quedan fuera, 3.3).
- **Pagar el porcentaje sobre lo cobrado.** Se descarta: liga la liquidación a la cobranza y la vuelve inestable (ADR-10).
- **Esperar al levantamiento.** Se descarta (decisión 51).

## Consecuencias

- US-13-2 (8 SP) y US-13-5 (tabla por ruta, vacíos y reparto por relevo) construyen el modelo.
- El levantamiento confirma qué esquema usa el cliente y carga sus tablas como datos.
- Un esquema nuevo requiere desarrollo y un ajuste de este ADR.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-13-1) |
| 30 nov 2026 | Redactado de nuevo como archivo a partir de lo aprobado en el chat. Agrega la decisión posterior del mismo día: datos de pago del operador opcionales (62). Para revisión de Luis antes de entrar al repositorio |
