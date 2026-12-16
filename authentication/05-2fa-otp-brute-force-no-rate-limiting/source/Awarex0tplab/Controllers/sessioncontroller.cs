using AwarexOtpLab.LabStorage;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/auth")]
public class SessionController : ControllerBase
{
    private readonly LabData _data;

    public SessionController(LabData data)
    {
        _data = data;
    }

    [HttpGet("session")]
    public IActionResult GetSession(
        [FromHeader(Name = "X-Session-Id")]
        string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return Unauthorized("Session required");

        if (!_data.Sessions.TryGetValue(
            sessionId, out var session))
            return Unauthorized("Invalid session");

        if (DateTime.UtcNow >= session.ExpiresAt)
            return Unauthorized("Session expired");

        return Ok(new
        {
            pendingMfa = session.PendingMfa,
            authenticated = !session.PendingMfa,
            expiresAt = session.ExpiresAt,
            nextPage = session.PendingMfa
                ? "/2fa"
                : "/dashboard"
        });
    }
}