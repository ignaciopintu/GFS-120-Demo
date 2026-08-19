# Glory GFS-120 Interface & Control Server
### Integración Serial y Panel de Control Web para Contadora/Clasificadora de Billetes Glory GFS-120 (Protocolo Nivel 2.5)

---

## 🌟 Descripción General

Este desarrollo es una plataforma profesional en **Node.js** diseñada para la comunicación, control y automatización de la contadora y clasificadora de billetes **Glory GFS-120**.

El sistema implementa el **Protocolo Oficial Glory Nivel 2.5** sobre RS232/USB (2400 baudios, 7E1), ofreciendo:
- Control de modos de conteo: **`DD` (Diferente Denominación)**, **`MIX` (Valuación Mixta)** y **`COUNT` (Conteo Simple de Piezas)**.
- **Control de Lotes (Batching) por Hardware**: Transmisión nativa de límites de lote para frenado físico instantáneo del motor.
- **Decodificación de tramas de 9 bytes (Status) y 72 bytes (Desglose de 16 denominaciones)** con verificación de checksum LRC/BCC.
- **Secuencia de Reseteo Automático (`RESET 010` + `CLEAR 015`)** al finalizar conteos.
- **Impresión Térmica Automática de Tickets (ESC/POS)** y base de datos persistente de transacciones (Excel / JSON).
- **Panel Web de Control**: Interfaz responsiva moderna para operadores con monitoreo en tiempo real.

---

## 🏗️ Arquitectura de la Solución

```mermaid
graph TD
    A[Panel Web Operador (HTML5/CSS3/JS)] -->|HTTP REST / Polling 400ms| B[Servidor Express (server.js)]
    
    subgraph "Capa de Integración Glory GFS-120"
        B --> C[gfs120StateMachine.js (Máquina de Estados & Parser de Tramas)]
        C --> D[gfs120Protocol.js (Protocolo Nivel 2.5)]
        D -->|Serial RS232/USB (2400 baud 7E1)| E[Glory GFS-120 Hardware]
    end

    subgraph "Servicios Auxiliares"
        B --> F[printer.js (Impresora Térmica ESC/POS)]
        B --> G[utils/db.js (Base de Datos Transaccional Excel)]
    end
```

---

## 🚀 Modos de Conteo Soportados

| Modo | Nombre Oficial | Descripción | Control de Lote (Batch) |
| :--- | :--- | :--- | :--- |
| **`DD`** | Diferente Denominación | Clasifica y cuenta billetes según el valor del primer billete reconocido. | ✅ **Por Hardware (1 a 200 piezas)** |
| **`MIX`** | Valuación Mixta | Conteo simultáneo de billetes de todas las denominaciones con valorización total. | ✅ **Hasta 200 piezas continuo** |
| **`COUNT`** | Conteo Simple | Conteo rápido de piezas brutas sin discriminación de denominación. | ✅ **Por Hardware (1 a 999 piezas)** |

---

## 📡 Catálogo de Endpoints API REST

### Estado y Configuración
* `GET /api/status` — Retorna el estado global de la máquina, sensores (Hopper, Stacker, Reject), lote actual y desglose detallado de las 16 denominaciones.
* `GET /api/mode` — Consulta el modo activo (`DD`, `MIX`, `COUNT`).
* `POST /api/mode` — Cambia e inicializa el modo en el hardware Glory (`{ "mode": "DD" }`).
* `POST /api/batch` — Configura el tamaño de lote en el hardware (`{ "batchLimit": 10 }`).

### Operaciones de Conteo
* `POST /api/start` — Inicializa la secuencia de reset y preparación del equipo (`RESET` → `CLEAR` → `MODE`).
* `POST /api/begin-count` — Habilita la sesión de conteo.
* `POST /api/continue-batch` — Reanuda el conteo para el siguiente lote.
* `POST /api/stop` — Detiene la sesión y resetea la máquina.
* `POST /api/finalize-count` — Registra la transacción, imprime el ticket de comprobante y envía `RESET + CLEAR` a la Glory.

---

## 🛠️ Instalación y Puesta en Marcha

### Opción 1: Ejecución en 1 Clic (Recomendado para Clientes / Operadores)
1. **Doble clic en `INICIAR_GFS120.bat`** (ubicado en la carpeta raíz o dentro de esta carpeta).
   - *Verifica si Node.js está instalado.*
   - *Instala dependencias automáticamente si es la primera vez.*
   - *Detecta automáticamente el puerto COM de la Glory GFS-120.*
   - *Abre el navegador automáticamente en `http://localhost:8080`.*
2. *(Opcional)* Doble clic en `CREAR_ACCESO_DIRECTO_ESCRITORIO.bat` para crear un icono de acceso directo en el escritorio.

---

### Opción 2: Ejecución Manual por Consola
```bash
# 1. Ingresar a la carpeta del proyecto
cd GFS120.Nodejs

# 2. Instalar dependencias (solo primera vez)
npm install

# 3. Iniciar el servidor con detección automática de hardware
node start_auto.js
```

Abrir el navegador en:
👉 **`http://localhost:8080`** *(Usuario: `admin` | Contraseña: `1234`)*
