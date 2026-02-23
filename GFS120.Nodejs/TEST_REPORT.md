# 🧪 Prueba de Comandos GFS120

## Resultados de Prueba - Windows COM6

Todos los comandos fueron probados exitosamente en Windows con COM6.

### ✅ Comandos Ejecutados

| # | Comando | Código | Descripción | Estado |
|---|---------|--------|-------------|--------|
| 1 | **RESET** | `010` | Resetea contadores en memoria | ✅ OK |
| 2 | **MODE MIX** | `012` | Establece modo Mixed | ✅ OK |
| 3 | **START** | `014` | Inicia el proceso de conteo | ✅ OK |
| 4 | **MODE CNT** | `017` | Establece modo Count | ✅ OK |
| 5 | **STATUS** | GET | Consulta estado actual (no envía comando serial) | ✅ OK |

### 📊 Respuesta de la Máquina

**Antes de START:**
- Estado: `0x40` (Listo/Idle)
- Todos los contadores en 0

**Después de START:**
- Estado: `0x50` (Esperando billetes...)
- La máquina está lista para recibir billetes

### 🔍 Logs Observados

```
[TX] 023031300332    → Enviando RESET (010)
[TX] 023031320330    → Enviando MODE MIX (012)
[TX] 023031340336    → Enviando START (014)
[TX] 023031370335    → Enviando MODE CNT (017)
[TX] 023031360334    → Polling STATUS (016) - automático cada 800ms

[RX] 02 36 37 40 ...  → Respuesta: Estado 0x40 (Idle)
[RX] 02 36 37 50 ...  → Respuesta: Estado 0x50 (Esperando billetes)
```

### 📡 Endpoints API

**POST Requests:**
- `http://localhost:8080/api/reset`
- `http://localhost:8080/api/mode-mix`
- `http://localhost:8080/api/start`
- `http://localhost:8080/api/mode-cnt`

**GET Requests:**
- `http://localhost:8080/api/status`
- `http://localhost:8080/api/debug-packet`
- `http://localhost:8080/api/debug-conteo`

### 💻 Cómo Ejecutar las Pruebas

```bash
# Opción 1: Script de prueba automático
node test_commands.js

# Opción 2: Manualmente con curl (en bash/WSL)
curl -X POST http://localhost:8080/api/start

# Opción 3: En el navegador
# Abrir: http://localhost:8080
# Y usar la interfaz web
```

---

**Conclusión:** ✅ Todos los comandos funcionan correctamente en Windows con COM6. El sistema detecta automáticamente el SO y configura el puerto correcto.
