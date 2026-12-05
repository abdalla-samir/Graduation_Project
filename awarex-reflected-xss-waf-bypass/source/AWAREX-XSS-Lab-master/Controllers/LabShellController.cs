using Microsoft.AspNetCore.Mvc;

namespace AWAREX_XSS_Lab.Controllers
{
    [ApiController]
    [Route("lab")]
    public class LabShellController : ControllerBase
    {
        private const string Flag =
            "AWAREX{REFLECTED_XSS_WAF_BYPASS}";

        [HttpPost("reveal")]
        public IActionResult Reveal()
        {
            if (!Request.Cookies.ContainsKey("lab_bypass"))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "No exploit detected." });
            }

            return Ok(new
            {
                flag = Flag,
                message = "Exploit confirmed."
            });
        }

        [HttpPost("check-flag")]
        public IActionResult CheckFlag([FromForm] string? flag)
        {
            var solved = string.Equals(
                flag?.Trim(),
                Flag,
                StringComparison.Ordinal);

            return Ok(new
            {
                solved,
                message = solved
                    ? "Challenge solved."
                    : "That is not the flag."
            });
        }
    }
}
