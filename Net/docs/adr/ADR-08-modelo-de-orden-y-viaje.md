# ADR-08: Modelo genérico de orden y viaje

**Estado:** Aceptado · **Fecha:** 30 nov 2026 · **Elemento:** SP-08-1

## Contexto

El viaje es el eje del producto (3; RFP 5). El modelo de viaje del primer cliente no se conoce y el levantamiento ya no bloquea el desarrollo (decisión 51). El producto necesita un modelo que cubra las variantes comunes sin rediseño: varias paradas, varios clientes, viaje redondo, viajes vacíos, relevos de operador y transbordos.

Restricciones que ya aplican:

- La Carta Porte debe estar timbrada o registrada antes de la salida (decisión 16); el viaje vacío no la requiere (decisión 60).
- La asignación valida disponibilidad y vencimientos (RFP 4.3).
- El monitoreo mide el viaje contra su plan (decisión 56).
- Los documentos tienen folio interno por sucursal (decisión 58).

## Decisión

1. **Orden de servicio:** lo que el cliente pide.
   - Lleva su cliente, su tarifa aplicable (ADR-07), sus paradas de servicio en orden (carga, descarga u otra, con domicilio y ventana de tiempo opcional) y sus mercancías.
   - Estados: Borrador → Confirmada → Asignada → En curso → Terminada, y Cancelada. Se cancela con motivo solo antes de En curso.
   - Toma su folio interno de la sucursal al confirmarse; los borradores no consumen folio.
2. **Viaje:** lo que la empresa ejecuta.
   - Estados: Programado → En ruta → En destino → Cerrado, y Cancelado.
   - Salir (pasar a En ruta) exige la Carta Porte, salvo los tipos de viaje exentos por configuración, que por omisión son los vacíos (US-08-5).
   - Cerrar exige las evidencias de entrega y el odómetro final.
   - Toma su folio interno de la sucursal al programarse.
3. **Relación orden–viaje de muchos a muchos.** El modelo admite que un viaje atienda varias órdenes (de uno o varios clientes) y que una orden se atienda con varios viajes. En el release 1 se habilita una orden en varios viajes; varias órdenes en un viaje queda en el modelo.
4. **Cargas.** Un viaje lleva una o varias cargas, cada una con su identificador, su cliente, su orden y su mercancía. Es la base para la carga consolidada y la paquetería, fuera del release 1 (decisión 61).
5. **Tramos.** Un viaje tiene uno o más tramos. Cada tramo lleva su unidad, hasta dos remolques, su operador y sus lecturas de odómetro inicial y final. La asignación de recursos es por tramo.
   - **Relevo:** cierra el tramo en una parada con su odómetro y abre otro con otro operador. Un operador con un tramo abierto en otro viaje no puede recibir un relevo.
   - **Transbordo** de unidad o remolque: usa el mismo mecanismo, pero se habilita cuando un cliente lo pida y se valide su Carta Porte.
6. **Viaje vacío.** Se registra sin orden y sin carga, con sus tramos y sus lecturas de odómetro. Existe para el odómetro, el combustible, el rendimiento y la liquidación. No requiere Carta Porte (decisión 60).
7. **Vuelta.** Agrupa los viajes consecutivos de una unidad (por ejemplo, ida con carga y regreso vacío o con otra carga). Cada viaje conserva su orden, su Carta Porte y su factura. La vuelta sirve para medir el rendimiento y, si el esquema lo dice, para liquidar (ADR-09).
8. **Plan del viaje.** Guarda la salida programada y la hora esperada de llegada a cada parada oficial y al destino, calculadas con los tiempos de la ruta. Si cambia la salida programada antes de salir, el plan se recalcula. Lo usa el monitoreo (E16).
9. **Perfil de conducción.** Cada viaje guarda el perfil de tiempos de conducción vigente al crearse (por omisión, el de la empresa), para que un viaje en Estados Unidos pueda usar el perfil FMCSA (decisión 63).
10. **Despacho con documentos vencidos.** Bloquea o avisa según la configuración de la empresa y el tipo de documento; al inicio, todos bloquean. Un despacho con aviso queda auditado (decisión 57).

## Alternativas consideradas

- **Un viaje por orden, sin tramos.** Se descarta: no admite relevos, transbordos, vacíos ni consolidación sin rediseño.
- **Paradas solo en el viaje, no en la orden.** Se descarta: la orden expresa lo que pidió el cliente y el viaje lo que se ejecutó; separarlos permite varios viajes por orden.
- **Esperar al levantamiento.** Se descarta (decisión 51).

## Consecuencias

- E08 crece con US-08-10 (plan del viaje), US-08-11 (vacíos y vueltas), US-08-12 (relevo) y US-08-13 (sus pantallas). US-08-1 y US-08-7 se reestiman.
- La liquidación (ADR-09) y el monitoreo (E16) usan los tramos para saber qué recorrió cada operador.
- Varias órdenes en un viaje, el transbordo y la carga consolidada solo requieren habilitarse, no rediseñarse.

## Historial

| Fecha | Cambio |
| --- | --- |
| 30 nov 2026 | Propuesta inicial y aprobación de Luis (SP-08-1) |
| 30 nov 2026 | Redactado de nuevo como archivo a partir de lo aprobado en el chat. Agrega las decisiones posteriores del mismo día: viaje vacío sin Carta Porte (60), cargas con identificador para la carga consolidada (61) y perfil de conducción del viaje (63). Para revisión de Luis antes de entrar al repositorio |
