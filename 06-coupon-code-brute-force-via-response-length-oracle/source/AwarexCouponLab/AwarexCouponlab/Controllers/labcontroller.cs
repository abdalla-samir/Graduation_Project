using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("lab")]
public class LabController : ControllerBase
{
    [HttpPost("check-flag")]
    public IActionResult CheckFlag([FromForm] string flag)
    {
        var solved = string.Equals(
            flag?.Trim(),
            LabData.Flag,
            StringComparison.Ordinal);

        return Ok(new
        {
            solved,
            message = solved
                ? "Challenge solved."
                : "That is not the flag. Keep looking."
        });
    }
}
