using AwarexOtpLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/lab")]
public class LabController : ControllerBase
{
    private const string Flag = "LAB{OTP_BRUTE_FORCE_NO_RATE_LIMIT}";

    [HttpGet("simulation")]
    public IActionResult Simulation()
    {
        var simulation = new OtpSecuritySimulation();

        return Ok(simulation.Compare());
    }

    [HttpPost("check-flag")]
    public IActionResult CheckFlag([FromForm] string flag)
    {
        var solved = string.Equals(
            flag?.Trim(), Flag, StringComparison.Ordinal);

        return Ok(new
        {
            Solved = solved,
            Message = solved
                ? "Challenge solved."
                : "That is not the flag."
        });
    }
}
