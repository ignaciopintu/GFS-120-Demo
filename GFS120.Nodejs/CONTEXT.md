# CONTEXT.md — GFS120.Nodejs

> **Última actualización:** 2026-03-10
> **Stack:** Node.js + Express + SerialPort + Custom Hardware
> **Fase actual:** MVP en desarrollo / Integración

---

## Estado Actual

El proyecto consiste en una interfaz REST (Node.js/Express) que abstrae y comunica con una máquina contadora GFS-120 por puerto Serie (RS232/USB) y con un controlador ESP32 de "Judas" para manejo de válvulas, ESCROW y dispositivos auxiliares.
La abstracción se basa en una máquina de estados que decodifica y transacciona los comandos directos a la validadora.

- [x] Conexión y protocolo GFS-120 (Serial)
- [x] Autostart y ciclo simmulado de reset
- [x] Endpoints para status, start, reset, stop
- [x] Integración Controlador Judas (ESP32)

---

## Decisiones de Arquitectura

**Decisión**: Arquitectura en 3 capas. GFS Protocol -> GFS State Machine -> Express Server.
**Por qué**: Permite desvincular el servidor HTTP de la lógica de negocio asíncrona serial de la validadora, habilitando un modo simulación para el desarrollo frontend remoto. (2026-03-10)

**Decisión**: Polling para ESP32.
**Por qué**: Mantiene el servidor informado del estado físico del hardware auxiliar de depósito. (2026-03-10)

---

## Deuda Técnica

- [ ] Revisión del cierre de sesión y log de denominaciones.
- [ ] Optimización del pooling serial para evitar saturación de logs (`server_final.log`).

---

## Qué NO Hacer

❌ No iniciar conteo automáticamente al iniciar sesión; primero la máquina debe inicializarse, esperar a que se introduzcan los billetes en el hopper, y luego habilitar de manera explícita la secuencia de conteo del usuario `CMD.START_COUNT`.

---

## Avances Recientes

- IAsetup configurado y skill `gfs120-nodejs` generado.
- Componentes principales (Express, Protocol, StateMachine, Printer, JudasController) aislados.

---

## Próximos Pasos

- [ ] Integrar el panel web actual (Frontend) y ajustarlo a los endpoints expuestos en `server.js`.
- [ ] Revisar la secuencia de impresión (Printer).

---

## Datos Operativos

| Dato | Valor |
|------|-------|
| Emulador | `isSimulation=true` default|
| Servidor API | `http://localhost:port_env` |
| Arranque principal | `node start_auto.js` |
| Interfaz Web | `/public` (estáticos) |

---

## Acuerdos con el Usuario

- Se deben preservar los scripts de inicialización nativos en C# y migrados al formato JS actual para la máquina de reconteo.

