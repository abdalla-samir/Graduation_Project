using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.LabStorage;
using AwarexCouponLab.Models;
using AwarexCouponLab.Services;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly LabData _data;
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public AuthController(
        LabData data,
        SessionService sessionService)
    {
        _data = data;
        _sessionService = sessionService;
    }

    [HttpPost("login")]
    public IActionResult Login(
        [FromForm] string username,
        [FromForm] string password)
    {
        var user = _data.Users.FirstOrDefault(u =>
            u.Username == username &&
            u.Password == password);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        var session = GetCurrentSession() ??
            _sessionService.CreateSession();

        session.UserId = user.Id;
        session.UserName = user.Username;
        session.DisplayName = user.Name;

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
            message = "Signed in successfully.",
            username = user.Username,
            name = user.Name
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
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
            message = "Signed out successfully."
        });
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        var session = GetCurrentSession();

        if (session == null || session.UserId == null)
            return Unauthorized();

        return Ok(new
        {
            username = session.UserName,
            name = session.DisplayName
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
