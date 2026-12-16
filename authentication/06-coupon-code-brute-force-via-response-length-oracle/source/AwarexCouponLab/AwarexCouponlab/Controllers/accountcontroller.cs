using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.Models;
using AwarexCouponLab.Services;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("account")]
public class AccountController : ControllerBase
{
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public AccountController(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public IActionResult MyAccount()
    {
        var session = GetCurrentSession();

        if (session == null || session.UserId == null)
            return Unauthorized(new
            {
                message = "Login required."
            });

        return Ok(new
        {
            username = session.UserName,
            name = session.DisplayName,
            email = session.UserName + "@awarex.test"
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
