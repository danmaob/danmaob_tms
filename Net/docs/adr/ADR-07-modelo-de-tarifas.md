# ADR-07: Modelo genérico de tarifas

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-06-1

## Contexto

La orden de servicio debe tomar la tarifa pactada con el cliente sin volver a capturarla (RFP 4.3 y 5). El esquema de tarifas del primer cliente no se conoce: el levantamiento arranca con el anticipo y ya no bloquea el desarrollo (decisión 51). Por eso el producto define un modelo que cubra las variantes comunes del autotransporte mexicano, y el levantamiento solo lo valida y lo configura.

Restricciones que ya aplican:

- Lo particular de un cliente se resuelve por configuración (3.2).
- Los cambios de tarifa se auditan (16).
- Las monedas del modelo son MXN y USD; cada empresa habilita las suyas (decisión 57).

## Decisión

1. **Alcance de la tarifa.** Una tarifa es de un cliente o general de la empresa. Ambas pueden ir ligadas a una ruta del catálogo o valer para cualquier ruta.
2. **Esquemas de cálculo:**

   | Esquema | Cálculo |
   | --- | --- |
   | Fija por viaje | Un importe por viaje |
   | Por kilómetro | Importe por kilómetro × kilómetros de la ruta o del viaje |
   | Por cantidad | Importe por unidad de medida (tonelada, metro cúbico, pieza u otra del catálogo) × cantidad de la mercancía |

   Los esquemas son un catálogo cerrado en código. Agregar uno nuevo es desarrollo, igual que un tipo de cuota nuevo (5.1).
3. **Cobro mínimo.** Opcional en cualquier esquema. Si el cálculo queda por debajo, se aplica el mínimo.
4. **Moneda y vigencia.** Cada tarifa tiene su moneda (de las habilitadas en la empresa) y su vigencia (desde y, opcionalmente, hasta). Dos tarifas con la misma combinación de cliente, ruta y esquema no pueden traslaparse en vigencia: el sistema rechaza la segunda.
5. **Tarifa aplicable.** Para una orden, el sistema busca la tarifa vigente en la fecha de la orden en este orden: del cliente y la ruta, del cliente sin ruta, general de la ruta y general sin ruta. Si no encuentra ninguna, la orden se captura con importe manual, y eso requiere un permiso.
6. **Cargos adicionales.** Un catálogo por empresa (maniobras, estadías, custodia u otros), cada uno con importe fijo o por unidad. Se agregan a la orden además de la tarifa. Los gastos repercutibles del ADR-10 entran como cargos adicionales.
7. **Copia en la orden.** La orden guarda una copia de la tarifa que tomó (esquema, importe, mínimo y moneda). Cambiar la tarifa después no altera órdenes existentes.
8. **Auditoría.** Toda alta, cambio o baja de una tarifa o de un cargo adicional queda auditada con su estado anterior y posterior.
9. **Permisos.** Cambiar tarifas o precios es un permiso sensible, por omisión solo en el rol Administrador (decisión 58).

## Alternativas consideradas

- **Esperar al levantamiento para modelar las tarifas.** Se descarta: detiene el desarrollo y ata el producto a un solo cliente.
- **Fórmulas libres configurables por el usuario.** Se descarta: complejidad y riesgo de errores sin una necesidad demostrada.
- **Matrices origen-destino por zonas.** Se pospone: la ruta del catálogo cubre el caso común; las zonas se agregan si un cliente las pide.

## Consecuencias

- US-06-5 (8 SP) y US-06-12 (5 SP) construyen el modelo; US-08-1 toma la tarifa aplicable.
- El levantamiento confirma qué esquemas usa el cliente y carga sus tarifas como datos.
- Un esquema nuevo requiere desarrollo y un ajuste de este ADR.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-06-1) |
| 30 nov 2026 | Redactado de nuevo como archivo a partir de lo aprobado en el chat, para revisión de Luis antes de entrar al repositorio |
