# CONTEXT.md — Glory GFS-120 Interface Server

> **Última actualización:** 2026-08-19
> **Stack:** Node.js + Express + SerialPort + ESC/POS Printer
> **Fase actual:** Integración de Hardware Glory GFS-120 Completa (Producción)

---

## Estado Actual

El proyecto es un servidor de integración y panel de control dedicado exclusivamente a la contadora/clasificadora **Glory GFS-120**:
1. **Comunicación Serial RS232/USB**: 2400 baudios (7E1), protocolo oficial Glory Nivel 2.5.
2. **Modos de Operación**:
   - `DD` (Diferente Denominación / Clasificación): Batcheo por hardware (1-200 u.).
   - `MIX` (Valuación Mixta): Conteo multidivisa continuo hasta 200 u.
   - `COUNT` (Conteo Simple): Conteo de piezas por hardware (1-999 u.).
3. **Control de Lotes**: Inyección dinámica de tramas Pattern B `254...` al detectar billetes en tolva.
4. **Ciclo de Reseteo**: Envío coordinado de `CMD.RESET` (`010`) y `CMD.CLEAR_RESULTS` (`015`) al finalizar conteos.
5. **Impresión de Tickets (ESC/POS)**: Impresión de comprobantes con detalle por denominación.
6. **Persistencia (Excel)**: Registro histórico de transacciones en `database.xlsx`.

---

## Decisiones de Arquitectura

- **Arquitectura en 3 capas desacopladas**: Protocol Layer (`gfs120Protocol.js`) -> State Machine Layer (`gfs120StateMachine.js`) -> Express REST Server (`server.js`).
- **Control nativo por hardware**: Se utiliza el comando de batching directo de la Glory para garantizar la parada mecánica instantánea del rodillo.
- **Frontend Responsivo Single-Page**: Interfaz HTML5/CSS3/Vanilla JS sin dependencias externas pesadas, con actualización reactiva cada 400ms.
