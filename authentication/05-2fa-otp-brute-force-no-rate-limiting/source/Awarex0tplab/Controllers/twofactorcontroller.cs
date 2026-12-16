using AwarexOtpLab.Models;
using AwarexOtpLab.LabStorage;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/2fa")]
public class TwoFactorController : ControllerBase
{
    private readonly LabData _data;

    public TwoFactorController(LabData data)
    {
        _data = data;
    }

    [HttpPost("verify")]
    public IActionResult Verify(VerifyOtpRequest request)
    {
        if (!_data.Sessions.TryGetValue(
            request.SessionId, out var session))
            return Unauthorized("Invalid session");

        if (!_data.OtpRecords.TryGetValue(
            request.SessionId, out var record))
            return BadRequest("OTP not found");

        lock (record)
        {
            if (record.IsUsed || !session.PendingMfa)
                return BadRequest("OTP already used");

            if (DateTime.UtcNow >= record.ExpiresAt ||
                DateTime.UtcNow >= session.ExpiresAt)
                return BadRequest("OTP expired");

            if (!string.Equals(
                record.Code,
                request.Code,
                StringComparison.Ordinal))
            {
                return Unauthorized("Incorrect OTP");
            }

            record.IsUsed = true;
            session.PendingMfa = false;

            session.ExpiresAt =
                DateTime.UtcNow.AddHours(1);

            return Ok(new
            {
                verified = true,
                pendingMfa = false,
                expiresIn = 3600,
                message = "Verification successful"
            });
        }
    }
}

public class VerifyOtpRequest
{
    public string SessionId { get; set; } = "";
    public string Code { get; set; } = "";
}