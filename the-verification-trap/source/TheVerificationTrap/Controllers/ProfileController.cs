using Microsoft.AspNetCore.Mvc;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/profile")]
public class ProfileController : LabControllerBase
{
    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });
        if (id != me.Id && !IsAdmin) return StatusCode(403, new { message = "You can only view your own profile." });

        var user = Store.FindUser(id);
        if (user == null) return NotFound(new { message = "User not found." });

        Store.RecordProfileView(SessionId, me.Id, user.Id, Session?.IsAdminBot == true);

        return Ok(new
        {
            user.Id,
            user.Username,
            user.Email,
            user.Bio,
            user.Role,
            user.IsEmailVerified,
            accountStatus = AccountStatus(user),
            user.JoinedAt
        });
    }
}
