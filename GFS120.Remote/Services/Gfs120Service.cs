using System.IO.Ports;
using System.Text.Json.Serialization;

namespace GFS120.Remote.Services;

public class Gfs120Service : BackgroundService
{
    private readonly ILogger<Gfs120Service> _logger;
    private readonly IConfiguration _configuration;
    private SerialPort _serialPort;
    private Timer _pollingTimer;

    // State Variables (matching frm120.cs logic)
    private readonly object _lock = new object();
    
    // Status Flags
    public bool WAITING { get; private set; }
    public bool COUNTING { get; private set; }
    public bool COUNTING_START_REQUEST { get; private set; }
    public int ESTADO_MAQUINA { get; private set; }
    public bool ACK { get; private set; }

    // Sensors
    public bool HOPPER { get; private set; }
    public bool STACKER { get; private set; }
    public bool REJECT { get; private set; }
    public bool DISCHARGING_FAILURE { get; private set; }
    public bool JAMING_ERROR { get; private set; }
    public bool COUNTING_ERROR { get; private set; }
    public bool ABNORMAL_DEVICE { get; private set; }
    public bool REJECT_FULL { get; private set; }
    public bool STACKER_FULL { get; private set; }

    // Logic Flags
    public bool CancelarConteo { get; set; }
    public bool ConteoIniciado { get; private set; }
    public bool Depositando { get; private set; }

    // Counters (Total)
    public double Piezas2 { get; private set; }
    public double Piezas5 { get; private set; }
    public double Piezas10 { get; private set; }
    public double Piezas20 { get; private set; }
    public double Piezas50 { get; private set; }
    public double Piezas100 { get; private set; }
    public double Piezas200 { get; private set; }
    public double Piezas500 { get; private set; }
    public double Piezas1000 { get; private set; }
    public double Piezas2000 { get; private set; }
    public double Piezas10000 { get; private set; }
    public double Piezas20000 { get; private set; }
    
    public double TotalPiezas { get; private set; }
    public double TotalImporte { get; private set; }

    // Snapshots (Current Batch)
    private int snapPiezas20 = 0;
    private int snapPiezas50 = 0;
    private int snapPiezas100 = 0;
    private int snapPiezas200 = 0;
    private int snapPiezas500 = 0;
    private int snapPiezas1000 = 0;
    private int snapPiezas2000 = 0;
    private int snapPiezas10000 = 0;
    private int snapPiezas20000 = 0;

    // Previous Totals
    private double parcial_20 = 0;
    private double parcial_50 = 0;
    private double parcial_100 = 0;
    private double parcial_200 = 0;
    private double parcial_500 = 0;
    private double parcial_1000 = 0;
    private double parcial_2000 = 0;
    private double parcial_10000 = 0;
    private double parcial_20000 = 0;

    // Debug Data
    public byte[] ConteoArray { get; private set; } = new byte[100];
    public byte[] LastPacket { get; private set; } = new byte[100];
    public int LastPacketLength { get; private set; } = 0;
    public string LblEstado { get; private set; } = "Iniciando Service...";
    public bool IsConnected => _serialPort != null && _serialPort.IsOpen;


    public Gfs120Service(ILogger<Gfs120Service> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        InitSerialPort();

        // Start polling loop
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // A. Preguntar estado a la máquina (Polling)
                ObtenerEstadoCuenta();

                // B. Update Logic based on Flags
                lock (_lock)
                {
                    if (WAITING) // "P"
                    {
                        LblEstado = "Esperando billetes...";
                    }
                    
                    if (COUNTING) // "Q"
                    {
                        LblEstado = "Contando...";
                        ObtenerConteoParcial();
                        CalculateTotals();
                    }

                    if (DISCHARGING_FAILURE || ABNORMAL_DEVICE || JAMING_ERROR)
                    {
                        LblEstado = "ERROR / ATASCO";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in polling loop");
            }

            await Task.Delay(200, stoppingToken);
        }
    }

    private void InitSerialPort()
    {
        try
        {
            var portName = _configuration.GetValue<string>("SerialPort:Name") ?? "COM6";
            // On Linux, default to /dev/ttyUSB0 if not specified
            if (!System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows) && portName == "COM6")
            {
                portName = "/dev/ttyUSB0";
            }
            
            _logger.LogInformation($"Opening Serial Port: {portName}");

            _serialPort = new SerialPort(portName, 2400, Parity.Even, 7, StopBits.One);
            _serialPort.Handshake = Handshake.None;
            _serialPort.ReadTimeout = 500;
            _serialPort.WriteTimeout = 500;
            _serialPort.DataReceived += SerialPort_DataReceived;
            _serialPort.Open();
            LblEstado = "Puerto Abierto";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open serial port");
            LblEstado = "Error Puerto: " + ex.Message;
        }
    }

    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (_serialPort == null || !_serialPort.IsOpen) return;
        
        List<byte> datosRecibidos = new List<byte>();
        try
        {
            // Read all available bytes
            // Wait slightly to gather full packet logic from original code
            Thread.Sleep(300); 
            
            while (_serialPort.BytesToRead > 0)
            {
                datosRecibidos.Add((byte)_serialPort.ReadByte());
            }

            if (datosRecibidos.Count == 0) return;

            ProcessData(datosRecibidos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading serial data");
        }
    }

    private void ProcessData(List<byte> datosRecibidos)
    {
        lock (_lock)
        {
            if (datosRecibidos.Count == 1)
            {
                ACK = (datosRecibidos[0] == 6);
                return;
            }

            // Calculate LRC
            byte lrc = 0;
            int i;
            // Iterate from index 1 to count-2 (exclude STX and ETX/Checksum byte position)
            // Original code: for (i = 1; i < datosRecibidos.Count - 1; i++) lrc ^= datosRecibidos[i];
            // Checksum is at buffer[Length-1] in original send logic, but here receiver logic:
            // if (datosRecibidos[i] == lrc) where i is count-1? No, original loop goes to Count-1.
            // Let's check original code:
            // for (i = 1; i < datosRecibidos.Count - 1; i++) { lrc ^= datosRecibidos[i]; }
            // if (datosRecibidos[i] == lrc) -> here i is Count-1 after loop.
            
            for (i = 1; i < datosRecibidos.Count - 1; i++)
            {
                lrc ^= datosRecibidos[i];
            }

            if (datosRecibidos[i] == lrc)
            {
                // Parse Status
                if (datosRecibidos.Count > 3) 
                    ESTADO_MAQUINA = datosRecibidos[3];

                switch (ESTADO_MAQUINA)
                {
                    case 80: WAITING = true; COUNTING = false; COUNTING_START_REQUEST = false; break; // "P"
                    case 81: COUNTING = true; WAITING = false; break; // "Q"
                    case 82: COUNTING_START_REQUEST = true; break; // "R"
                }

                if (datosRecibidos.Count > 6)
                {
                    HOPPER = (datosRecibidos[5] & 0x01) != 0;
                    STACKER = (datosRecibidos[5] & 0x02) != 0;
                    REJECT = (datosRecibidos[5] & 0x04) != 0;
                    DISCHARGING_FAILURE = (datosRecibidos[5] & 0x08) != 0;
                    REJECT_FULL = (datosRecibidos[5] & 0x10) != 0;
                    STACKER_FULL = (datosRecibidos[5] & 0x20) != 0;

                    JAMING_ERROR = (datosRecibidos[6] & 0x01) != 0;
                    COUNTING_ERROR = (datosRecibidos[6] & 0x02) != 0;
                    ABNORMAL_DEVICE = (datosRecibidos[6] & 0x04) != 0;
                }

                // Save Debug Data
                LastPacketLength = Math.Min(datosRecibidos.Count, 100);
                for (int k = 0; k < LastPacketLength; k++)
                    LastPacket[k] = datosRecibidos[k];

                // Parse Denominations (Offsets from original code: protocol with 72 bytes)
                if (datosRecibidos.Count >= 46) 
                {
                    snapPiezas100 = (datosRecibidos[45] - 48);
                    snapPiezas200 = (datosRecibidos[42] - 48);
                    snapPiezas500 = (datosRecibidos[39] - 48);
                    snapPiezas1000 = (datosRecibidos[36] - 48);
                    snapPiezas2000 = (datosRecibidos[33] - 48);
                    snapPiezas10000 = (datosRecibidos[30] - 48);
                    snapPiezas20000 = (datosRecibidos[27] - 48);
                }

                // Fill Conteo Debug Array
                for (int k = 0; k < 24 && (k + 7) < datosRecibidos.Count; k++)
                    ConteoArray[k] = datosRecibidos[k + 7];
            }
        }
    }

    private void ObtenerConteoParcial()
    {
        // Logic from original code to accumulate counts
        if (snapPiezas20 == 0 && snapPiezas50 == 0 && snapPiezas100 == 0 && 
            snapPiezas200 == 0 && snapPiezas500 == 0 && snapPiezas1000 == 0 && 
            snapPiezas2000 == 0 && snapPiezas10000 == 0 && snapPiezas20000 == 0)
        {
            parcial_20 = Piezas20;
            parcial_50 = Piezas50;
            parcial_100 = Piezas100;
            parcial_200 = Piezas200;
            parcial_500 = Piezas500;
            parcial_1000 = Piezas1000;
            parcial_2000 = Piezas2000;
            parcial_10000 = Piezas10000;
            parcial_20000 = Piezas20000;
        }

        Piezas20 = parcial_20 + snapPiezas20;
        Piezas50 = parcial_50 + snapPiezas50;
        Piezas100 = parcial_100 + snapPiezas100;
        Piezas200 = parcial_200 + snapPiezas200;
        Piezas500 = parcial_500 + snapPiezas500;
        Piezas1000 = parcial_1000 + snapPiezas1000;
        Piezas2000 = parcial_2000 + snapPiezas2000;
        Piezas10000 = parcial_10000 + snapPiezas10000;
        Piezas20000 = parcial_20000 + snapPiezas20000;
    }

    private void CalculateTotals()
    {
        // importe2, importe5 etc are implicit
        TotalPiezas = Piezas2 + Piezas5 + Piezas10 + Piezas20 + Piezas50 + Piezas100 + 
                     Piezas200 + Piezas500 + Piezas1000 + Piezas2000 + Piezas10000 + Piezas20000;
        
        TotalImporte = (Piezas2 * 2) + (Piezas5 * 5) + (Piezas10 * 10) + 
                       (Piezas20 * 20) + (Piezas50 * 50) + (Piezas100 * 100) + 
                       (Piezas200 * 200) + (Piezas500 * 500) + (Piezas1000 * 1000) + 
                       (Piezas2000 * 2000) + (Piezas10000 * 10000) + (Piezas20000 * 20000);
    }

    private void EnviarPuertoSerie(byte[] Datos)
    {
        if (_serialPort == null || !_serialPort.IsOpen) return;

        byte[] buffer = new byte[Datos.Length + 3];
        byte lrc = 0;
        int i;

        buffer[0] = 0x02;  // STX
        buffer[buffer.Length - 2] = 0x03; // ETX
        
        for (i = 0; i < Datos.Length; i++)
            buffer[i + 1] = Datos[i];

        for (i = 1; i < buffer.Length - 1; i++)
            lrc ^= buffer[i];

        buffer[buffer.Length - 1] = lrc;

        try
        {
            _serialPort.Write(buffer, 0, buffer.Length);
            Thread.Sleep(400); // Original delay
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing to serial port");
            LblEstado = "Error Write: " + ex.Message;
        }
    }

    // Commands
    public void SendReset()
    {
        EnviarPuertoSerie(new byte[] { 0x30, 0x31, 0x30 });
        ResetCounters();
    }

    public void SendStartCount()
    {
        EnviarPuertoSerie(new byte[] { 0x30, 0x31, 0x34 });
    }

    public void ObtenerEstadoCuenta()
    {
        EnviarPuertoSerie(new byte[] { 0x30, 0x31, 0x36 });
    }

    public void SetModeMIX()
    {
        EnviarPuertoSerie(new byte[] { 0x30, 0x31, 0x32 });
    }

    public void SetModeCNT()
    {
        EnviarPuertoSerie(new byte[] { 0x30, 0x31, 0x37 });
    }

    public void ResetCounters()
    {
        lock (_lock)
        {
            Piezas2 = Piezas5 = Piezas10 = Piezas20 = Piezas50 = Piezas100 = 0;
            Piezas200 = Piezas500 = Piezas1000 = Piezas2000 = Piezas10000 = Piezas20000 = 0;
            parcial_20 = parcial_50 = parcial_100 = parcial_200 = parcial_500 = 
            parcial_1000 = parcial_2000 = parcial_10000 = parcial_20000 = 0;
            
            snapPiezas20 = snapPiezas50 = snapPiezas100 = snapPiezas200 = snapPiezas500 = 
            snapPiezas1000 = snapPiezas2000 = snapPiezas10000 = snapPiezas20000 = 0;
            
            TotalPiezas = 0;
            TotalImporte = 0;
            LblEstado = "Contadores Reseteados";
        }
    }
}
