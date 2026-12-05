using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.DTOs;
using TheVerificationTrap.Services;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : LabControllerBase
{
    private readonly AuthService auth;
    private readonly SessionStore sessions;
    private readonly IConfiguration config;

    public AuthController(AuthService auth, SessionStore sessions, IConfiguration config)
    {
        this.auth = auth;
        this.sessions = sessions;
        this.config = config;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        var (user, error) = auth.Register(request);
        if (error != null) return BadRequest(new { message = error });

        return Ok(new
        {
            message = "Registration successful. Confirm your email to continue.",
            userId = user!.Id
        });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var (user, error) = auth.Login(request);
        if (error != null) return Unauthorized(new { message = error });

        var minutes = int.TryParse(config["Lab:SessionMinutes"], out var m) ? m : 480;
        var session = sessions.Create(user!, minutes);

        Response.Cookies.Append(SessionMiddleware.CookieName, session.SessionId, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = "/",
            Expires = session.ExpiresAt
        });

        return Ok(new
        {
            user = new
            {
                user!.Id,
                user.Username,
                user.Email,
                user.Role,
                user.IsEmailVerified,
                accountStatus = AccountStatus(user)
            }
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        if (Session != null) sessions.Remove(Session.SessionId);
        Response.Cookies.Delete(SessionMiddleware.CookieName);
        return Ok(new { message = "Logged out" });
    }

    [HttpGet("me")]
    public IActionResult CurrentSession()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        return Ok(new
        {
            Me.Id,
            Me.Username,
            Me.Email,
            Me.Role,
            Me.IsEmailVerified,
            accountStatus = AccountStatus(Me)
        });
    }
}
