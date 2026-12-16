using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.Services;
using AwarexCouponLab.Models;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("api/session")]
public class SessionController : ControllerBase
{
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public SessionController(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("start")]
    public IActionResult StartSession()
    {
        var existingSession = GetCurrentSession();

        if (existingSession != null)
        {
            return Ok(new
            {
                message = "Session already started",
                isCompleted = existingSession.IsCompleted
            });
        }

        var session = _sessionService.CreateSession();

        Response.Cookies.Append(
            CookieName,
            session.Id.ToString(),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                MaxAge = TimeSpan.FromHours(2),
                Path = "/"
            }
        );

        return Ok(new
        {
            message = "Lab session started",
            isCompleted = false
        });
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        var session = GetCurrentSession();

        if (session == null)
        {
            return Unauthorized(new
            {
                message = "No active lab session"
            });
        }

        return Ok(new
        {
            isCompleted = session.IsCompleted,
            couponAttempts = session.CouponAttempts,
            createdAt = session.CreatedAt,
            completedAt = session.CompletedAt
        });
    }

    [HttpPost("reset")]
    public IActionResult ResetSession()
    {
        var session = GetCurrentSession();

        if (session != null)
        {
            _sessionService.DeleteSession(session.Id);
        }

        Response.Cookies.Delete(CookieName, new CookieOptions
        {
            Path = "/"
        });

        return Ok(new
        {
            message = "Lab session reset successfully"
        });
    }

    private LabSession? GetCurrentSession()
    {
        if (!Request.Cookies.TryGetValue(
            CookieName, out var value))
        {
            return null;
        }

        if (!Guid.TryParse(value, out var sessionId))
            return null;

        return _sessionService.GetSession(sessionId);
    }
}
