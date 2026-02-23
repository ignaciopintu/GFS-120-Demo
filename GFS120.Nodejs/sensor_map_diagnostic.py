#!/usr/bin/env python3
"""
GFS-120 Interactive Sensor Mapper (Python / Linux Version)
═══════════════════════════════════════════════════════════
Expert: Telemetry & Embedded Systems
Target: Raspberry Pi 5 / Ubuntu

Dependencies: pip install pyserial
"""

import serial
import time
import sys
import select
import tty
import termios
from datetime import datetime

# ─── CONFIGURATION ──────────────────────────────────────────
# Typical Linux ports: /dev/ttyUSB0 (USB-Serial) or /dev/ttyAMA0 (UART)
PORT_NAME = '/dev/ttyUSB0' 
BAUD_RATE = 2400
POLL_INTERVAL = 0.3  # Seconds

# Protocol Constants
STX = 0x02
ETX = 0x03
STATUS_CMD = b"016"

def build_status_frame():
    frame = bytearray([STX]) + STATUS_CMD + bytearray([ETX])
    lrc = 0
    for i in range(1, len(frame)):
        lrc ^= frame[i]
    frame.append(lrc)
    return bytes(frame)

# ─── STATE ──────────────────────────────────────────────────
prev_sr3 = None
last_change = None
sensor_map = {} # bit -> label

def get_timestamp():
    return datetime.now().strftime("%H:%M:%S")

def to_bin(byte):
    return bin(byte)[2:].zfill(8)

def to_hex(byte):
    return f"0x{byte:02X}"

# ─── KEYBOARD UTILS (NON-BLOCKING) ──────────────────────────
def get_key():
    fd = sys.stdin.fileno()
    old_settings = termios.tcgetattr(fd)
    try:
        tty.setraw(sys.stdin.fileno())
        ch = sys.stdin.read(1)
    finally:
        termios.tcsetattr(fd, termios.TCSADRAIN, old_settings)
    return ch

# ─── RX PROCESSING ──────────────────────────────────────────
def process_sr3(sr3):
    global prev_sr3, last_change
    
    if prev_sr3 is None:
        prev_sr3 = sr3
        print(f"\n[{get_timestamp()}] BASELINE HEX: {to_hex(sr3)} | BIN: {to_bin(sr3)} | ESTADO INICIAL")
        return

    if sr3 != prev_sr3:
        xor = sr3 ^ prev_sr3
        changed_bit = -1
        for i in range(8):
            if xor & (1 << i):
                changed_bit = i
                break
        
        mask = to_hex(1 << changed_bit)
        last_change = {"bit": changed_bit, "mask": mask, "value": (sr3 >> changed_bit) & 1}
        
        print(f"\n[{get_timestamp()}] HEX: {to_hex(sr3)} | BIN: {to_bin(sr3)} | <-- CAMBIO DETECTADO (Bit {changed_bit})")
        print(f"    -> Presioná 'E' (Hopper), 'R' (Reject) o 'B' (Batch) para etiquetar... ", end="", flush=True)
        
        prev_sr3 = sr3

def finish(ser):
    print("\n\n  ⏹  SESIÓN FINALIZADA")
    print("\n  ─── CONSTANTES RESULTANTES ───")
    
    for label in ['ENTRADA', 'RECHAZO', 'BATCH']:
        bit = next((k for k, v in sensor_map.items() if label in v), None)
        if bit is not None:
            mask = to_hex(1 << bit)
            print(f"  SENSOR_{label} = {mask}  # Bit {bit}")
            
    print("\n  ──────────────────────────────")
    if ser: ser.close()
    sys.exit(0)

# ─── MAIN ───────────────────────────────────────────────────
def main():
    print("\033[H\033[J") # Clear screen
    print("""
  ╔══════════════════════════════════════════════════════════════╗
  ║       DIAGNÓSTICO DE SENSORES GFS-120 (PYTHON / LINUX)       ║
  ╠══════════════════════════════════════════════════════════════╣
  ║ Puerto: {:<20} | 2400 7E1                  ║
  ╚══════════════════════════════════════════════════════════════╝
    """.format(PORT_NAME))

    try:
        ser = serial.Serial(
            port=PORT_NAME,
            baudrate=BAUD_RATE,
            bytesize=serial.SEVENBITS,
            parity=serial.PARITY_EVEN,
            stopbits=serial.STOPBITS_ONE,
            timeout=0.1
        )
    except Exception as e:
        print(f"\n  ❌ ERROR: No se pudo abrir el puerto {PORT_NAME}.")
        print(f"     Comandos sugeridos:\n     - sudo chmod 666 {PORT_NAME}\n     - sudo usermod -a -G dialout $USER")
        sys.exit(1)

    print(f"  ✅ Conectado a {PORT_NAME}. Esperando cambios...")
    
    buffer = bytearray()
    
    try:
        while True:
            # Poll Status
            ser.write(build_status_frame())
            
            # Read response
            start_time = time.time()
            while time.time() - start_time < POLL_INTERVAL:
                # Non-blocking key check
                if select.select([sys.stdin], [], [], 0)[0]:
                    key = get_key().upper()
                    if key == '\x03': # Ctrl+C
                        finish(ser)
                    if key in ['E', 'R', 'B']:
                        if last_change:
                            labels = {'E': 'SENSOR_ENTRADA', 'R': 'SENSOR_RECHAZO', 'B': 'SENSOR_BATCH'}
                            sensor_map[last_change['bit']] = labels[key]
                            print(f"\n  [OK] Bit {last_change['bit']} ({last_change['mask']}) -> {labels[key]}")
                        else:
                            print("\n  [!] Sin cambios detectados aún.")

                # Serial Read
                if ser.in_waiting:
                    new_data = ser.read(ser.in_waiting)
                    buffer.extend(new_data)
                    
                    # Parse frames
                    while STX in buffer:
                        stx_idx = buffer.find(STX)
                        buffer = buffer[stx_idx:]
                        
                        etx_idx = buffer.find(ETX, 1)
                        if etx_idx == -1 or len(buffer) < etx_idx + 2:
                            break
                            
                        frame = buffer[:etx_idx + 2]
                        buffer = buffer[etx_idx + 2:]
                        
                        # Validate LRC
                        calc_lrc = 0
                        for i in range(1, len(frame) - 1):
                            calc_lrc ^= frame[i]
                            
                        if calc_lrc == frame[-1]:
                            if len(frame) >= 6:
                                process_sr3(frame[5])
                                
            time.sleep(0.01)

    except KeyboardInterrupt:
        finish(ser)

if __name__ == "__main__":
    main()
