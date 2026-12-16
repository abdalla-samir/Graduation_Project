using AwarexOtpLab.LabStorage;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly LabData _data;

    public DashboardController(LabData data)
    {
        _data = data;
    }

    [HttpGet]
    public IActionResult GetDashboard(
        [FromHeader(Name = "X-Session-Id")]
        string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return Unauthorized("Session required");

        if (!_data.Sessions.TryGetValue(
            sessionId, out var session))
        {
            return Unauthorized("Invalid session");
        }

        if (DateTime.UtcNow >= session.ExpiresAt)
            return Unauthorized("Session expired");

        if (session.PendingMfa)
        {
            return StatusCode(
                403, "Two-factor verification required");
        }

        var student = _data.Students.FirstOrDefault(
            s => s.Id == session.StudentId);

        if (student == null)
            return NotFound("Student not found");

        return Ok(new
        {
            studentId = student.Id,
            fullName = student.FullName,
            email = student.Email,
            twoFactorEnabled = student.TwoFactorEnabled,
            authenticated = true,
            message = "Welcome to Student Dashboard",
            flag = student.Username == "omar"
                ? "LAB{OTP_BRUTE_FORCE_NO_RATE_LIMIT}"
                : null
        });
    }
}