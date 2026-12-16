using AwarexOtpLab.LabStorage;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/auth")]
public class LogoutController : ControllerBase
{
    private readonly LabData _data;

    public LogoutController(LabData data)
    {
        _data = data;
    }

    [HttpPost("logout")]
    public IActionResult Logout(
        [FromHeader(Name = "X-Session-Id")]
        string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return Unauthorized("Session required");

        _data.Sessions.TryRemove(sessionId, out _);

        _data.OtpRecords.TryRemove(sessionId, out _);

        return Ok(new
        {
            message = "Logged out successfully"
        });
    }
}