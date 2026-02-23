using System.IO.Ports;

namespace GFS120.Core;

public class GFS120Manager : IDisposable
{
    private SerialPort? _port;
    private readonly string _portName;
    private readonly int _baudRate;
    private byte[] _buffer = Array.Empty<byte>();
    private const int FRAME_LENGTH = 72;

    public event EventHandler<GFS120State>? StateUpdated;

    public GFS120Manager(string portName, int baudRate = 2400)
    {
        _portName = portName;
        _baudRate = baudRate;
    }

    public void Connect()
    {
        if (_port != null && _port.IsOpen)
            return;

        try
        {
            _port = new SerialPort
            {
                PortName = _portName,
                BaudRate = _baudRate,
                DataBits = 7,
                Parity = Parity.Even,
                StopBits = StopBits.One
            };

            _port.DataReceived += OnDataReceived;
            _port.Open();
            Console.WriteLine($"[GFS120] ✅ Connected to {_portName} at {_baudRate} baud");
            Console.WriteLine($"[GFS120] Config: 7 data bits, Even parity, 1 stop bit");

            // Start polling
            _ = Task.Run(PollLoop);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"[GFS120] ❌ ERROR: Port {_portName} is in use by another application");
            Console.WriteLine($"[GFS120] Details: {ex.Message}");
            throw;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[GFS120] ❌ ERROR: Could not open {_portName}");
            Console.WriteLine($"[GFS120] Details: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GFS120] ❌ UNEXPECTED ERROR connecting to {_portName}");
            Console.WriteLine($"[GFS120] Type: {ex.GetType().Name}");
            Console.WriteLine($"[GFS120] Message: {ex.Message}");
            throw;
        }
    }

    private async Task PollLoop()
    {
        while (_port != null && _port.IsOpen)
        {
            try
            {
                SendCommand("016"); // Request status
                await Task.Delay(800);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GFS120] Poll error: {ex.Message}");
            }
        }
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (_port == null) return;

        try
        {
            int bytesToRead = _port.BytesToRead;
            byte[] newData = new byte[bytesToRead];
            _port.Read(newData, 0, bytesToRead);

            // Append to buffer
            byte[] combined = new byte[_buffer.Length + newData.Length];
            _buffer.CopyTo(combined, 0);
            newData.CopyTo(combined, _buffer.Length);
            _buffer = combined;

            ProcessBuffer();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GFS120] Data receive error: {ex.Message}");
        }
    }

    private void ProcessBuffer()
    {
        while (_buffer.Length >= FRAME_LENGTH)
        {
            // Look for STX (0x02)
            int stxIndex = Array.IndexOf(_buffer, (byte)0x02);

            if (stxIndex == -1)
            {
                // No STX found, discard buffer
                _buffer = Array.Empty<byte>();
                return;
            }

            if (stxIndex > 0)
            {
                // Discard noise before STX
                _buffer = _buffer[stxIndex..];
            }

            // Check if we have enough data
            if (_buffer.Length < FRAME_LENGTH)
                return;

            // Extract packet
            byte[] packet = _buffer[..FRAME_LENGTH];
            _buffer = _buffer[FRAME_LENGTH..];

            // Parse and notify
            var state = GFS120Parser.Parse(packet);
            if (state != null)
            {
                StateUpdated?.Invoke(this, state);
            }
        }
    }

    public void SendCommand(string command)
    {
        if (_port == null || !_port.IsOpen)
        {
            Console.WriteLine("[GFS120] Port not open, command dropped");
            return;
        }

        // Build frame: STX + command + ETX + LRC
        byte[] commandBytes = System.Text.Encoding.ASCII.GetBytes(command);
        byte[] frame = new byte[commandBytes.Length + 3];
        frame[0] = 0x02; // STX
        commandBytes.CopyTo(frame, 1);
        frame[frame.Length - 2] = 0x03; // ETX

        // Calculate LRC
        byte lrc = 0;
        for (int i = 1; i < frame.Length - 1; i++)
        {
            lrc ^= frame[i];
        }
        frame[frame.Length - 1] = lrc;

        _port.Write(frame, 0, frame.Length);
        Console.WriteLine($"[GFS120] TX: {command}");
    }

    public void SendReset() => SendCommand("010");
    public void SendStart() => SendCommand("014");
    public void SendModeMix() => SendCommand("012");
    public void SendModeCount() => SendCommand("017");

    public void Dispose()
    {
        if (_port != null)
        {
            if (_port.IsOpen)
                _port.Close();
            _port.Dispose();
        }
    }
}
