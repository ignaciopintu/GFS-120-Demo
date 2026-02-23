namespace GFS120.Core;

public static class GFS120Parser
{
    public static GFS120State? Parse(byte[] packet)
    {
        // Validate STX
        if (packet.Length < 72 || packet[0] != 0x02)
        {
            Console.WriteLine($"[PARSER] Invalid STX or length: {packet.Length}");
            return null;
        }

        // Verify ETX at position 70
        if (packet[70] != 0x03)
        {
            Console.WriteLine($"[PARSER] Invalid ETX at position 70: 0x{packet[70]:X2}");
            return null;
        }

        // Verify LRC
        byte calcLrc = 0;
        for (int i = 1; i < 71; i++)
        {
            calcLrc ^= packet[i];
        }
        if (calcLrc != packet[71])
        {
            Console.WriteLine($"[PARSER] Bad checksum. Calc: 0x{calcLrc:X2}, Recv: 0x{packet[71]:X2}");
            return null;
        }

        var state = new GFS120State();

        // Parse state byte (position 3)
        state.StateByte = packet[3];
        state.StateText = packet[3] switch
        {
            0x50 => "WAITING",      // 'P'
            0x51 => "COUNTING",     // 'Q'
            0x52 => "START_REQUEST",// 'R'
            0x40 => "IDLE",         // '@'
            _ => $"UNKNOWN(0x{packet[3]:X2})"
        };

        state.Waiting = packet[3] == 0x50;
        state.Counting = packet[3] == 0x51;
        state.CountingStartRequest = packet[3] == 0x52;

        // Parse flags (positions 5 and 6)
        state.Flag1 = packet[5];
        state.Flag2 = packet[6];

        state.Hopper = (packet[5] & 0x01) != 0;
        state.Reject = (packet[5] & 0x04) != 0;
        state.Stacker = (packet[5] & 0x02) != 0;
        state.DischargingFailure = (packet[5] & 0x08) != 0;
        state.RejectFull = (packet[5] & 0x10) != 0;
        state.StackerFull = (packet[5] & 0x20) != 0;

        state.JamingError = (packet[6] & 0x01) != 0;
        state.CountingError = (packet[6] & 0x02) != 0;
        state.AbnormalDevice = (packet[6] & 0x04) != 0;

        // Parse denomination counts (ASCII digits at specific positions)
        // Based on C# code: positions 27, 30, 33, 36, 39, 42, 45
        state.Counts[20000] = ParseDigit(packet[27]);
        state.Counts[10000] = ParseDigit(packet[30]);
        state.Counts[2000] = ParseDigit(packet[33]);
        state.Counts[1000] = ParseDigit(packet[36]);
        state.Counts[500] = ParseDigit(packet[39]);
        state.Counts[200] = ParseDigit(packet[42]);
        state.Counts[100] = ParseDigit(packet[45]);

        Console.WriteLine($"[PARSER] State: {state.StateText}, Total: ${state.TotalAmount}, Pieces: {state.TotalPieces}");

        return state;
    }

    private static int ParseDigit(byte b)
    {
        // ASCII '0' = 48, '9' = 57
        if (b >= 48 && b <= 57)
            return b - 48;
        return 0;
    }
}
