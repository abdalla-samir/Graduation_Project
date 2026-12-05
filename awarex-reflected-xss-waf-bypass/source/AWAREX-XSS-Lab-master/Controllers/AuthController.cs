using Microsoft.AspNetCore.Mvc;
using AWAREX_XSS_Lab.Data;

namespace AWAREX_XSS_Lab.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly LabData _users;
        private readonly SessionData _sessions;

        public AuthController(LabData users, SessionData sessions)
        {
            _users = users;
            _sessions = sessions;
        }

        [HttpPost("login")]
        public IActionResult Login(
            [FromForm] string? username,
            [FromForm] string? password)
        {
            var user = _users.Users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);

            if (user == null)
                return Unauthorized(new
                {
                    message = "Invalid credentials"
                });

            var session = new LabSession
            {
                SessionId = Guid.NewGuid().ToString("N"),
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddHours(8)
            };

            lock (_sessions.Sessions)
                _sessions.Sessions.Add(session);

            Response.Cookies.Append(
                "lab_session",
                session.SessionId,
                new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = Request.IsHttps
                });

            return Ok(new
            {
                message = "Signed in."
            });
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            var user = CurrentUser();

            if (user == null)
                return Unauthorized(new
                {
                    message = "Login required."
                });

            return Ok(new
            {
                name = user.Name,
                username = user.Username,
                role = user.Role
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            if (Request.Cookies.TryGetValue(
                "lab_session", out var sessionId))
            {
                lock (_sessions.Sessions)
                    _sessions.Sessions.RemoveAll(
                        s => s.SessionId == sessionId);
            }

            Response.Cookies.Delete("lab_session");

            return Ok(new
            {
                message = "Logged out"
            });
        }

        private LabUser? CurrentUser()
        {
            if (!Request.Cookies.TryGetValue(
                "lab_session", out var sessionId))
                return null;

            LabSession? session;

            lock (_sessions.Sessions)
                session = _sessions.Sessions.FirstOrDefault(s =>
                    s.SessionId == sessionId &&
                    s.ExpiresAt > DateTime.UtcNow);

            if (session == null)
                return null;

            return _users.Users.FirstOrDefault(
                u => u.Id == session.UserId);
        }
    }
}
