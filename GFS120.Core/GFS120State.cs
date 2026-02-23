namespace GFS120.Core;

public class GFS120State
{
    public byte StateByte { get; set; }
    public string StateText { get; set; } = "";
    public byte Flag1 { get; set; }
    public byte Flag2 { get; set; }
    
    // Flags parsed from Status Register 1 and 2
    public bool Waiting { get; set; }
    public bool Counting { get; set; }
    public bool CountingStartRequest { get; set; }
    public bool Hopper { get; set; }
    public bool Reject { get; set; }
    public bool Stacker { get; set; }
    public bool DischargingFailure { get; set; }
    public bool RejectFull { get; set; }
    public bool StackerFull { get; set; }
    public bool JamingError { get; set; }
    public bool CountingError { get; set; }
    public bool AbnormalDevice { get; set; }

    // Denomination counts
    public Dictionary<int, int> Counts { get; set; } = new();

    public int TotalPieces => Counts.Values.Sum();
    public int TotalAmount => Counts.Sum(kv => kv.Key * kv.Value);
}
