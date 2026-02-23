using GFS120.Core;
using Microsoft.AspNetCore.Mvc;

namespace GFS120.Web.Controllers;

[ApiController]
[Route("api")]
public class GFS120Controller : ControllerBase
{
    private readonly GFS120Manager _manager;
    private GFS120State? _lastState;

    public GFS120Controller(GFS120Manager manager)
    {
        _manager = manager;
        _manager.StateUpdated += OnStateUpdated;
    }

    private void OnStateUpdated(object? sender, GFS120State state)
    {
        _lastState = state;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        if (_lastState == null)
        {
            return Ok(new
            {
                state = "UNKNOWN",
                total = 0,
               pieces = 0,
                counts = new Dictionary<int, int>()
            });
        }

        return Ok(new
        {
            state = _lastState.StateText,
            stateByte = $"0x{_lastState.StateByte:X2}",
            total = _lastState.TotalAmount,
            pieces = _lastState.TotalPieces,
            counts = _lastState.Counts,
            flags = new
            {
                waiting = _lastState.Waiting,
                counting = _lastState.Counting,
                startRequest = _lastState.CountingStartRequest,
                hopper = _lastState.Hopper,
                reject = _lastState.Reject,
                dischargingFailure = _lastState.DischargingFailure,
                jamingError = _lastState.JamingError,
                countingError = _lastState.CountingError,
                abnormalDevice = _lastState.AbnormalDevice
            }
        });
    }

    [HttpPost("start")]
    public IActionResult Start()
    {
        _manager.SendStart();
        return Ok(new { message = "START command sent" });
    }

    [HttpPost("reset")]
    public IActionResult Reset()
    {
        _manager.SendReset();
        _lastState = null; // Clear state
        return Ok(new { message = "RESET command sent" });
    }

    [HttpPost("mode-mix")]
    public IActionResult ModeMix()
    {
        _manager.SendModeMix();
        return Ok(new { message = "MODE MIX command sent" });
    }

    [HttpPost("mode-cnt")]
    public IActionResult ModeCount()
    {
        _manager.SendModeCount();
        return Ok(new { message = "MODE COUNT command sent" });
    }
}
