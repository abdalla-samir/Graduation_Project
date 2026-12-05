using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.Models;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : LabControllerBase
{
    [HttpGet("reports")]
    public IActionResult Reports()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        if (!IsAdmin) return StatusCode(403, new { message = "Administrator access required." });

        lock (Store.Gate)
        {
            var list = Store.Reports
                .OrderByDescending(r => r.CreatedAt)
                .Select(r =>
                {
                    var thread = Store.Threads.FirstOrDefault(t => t.Id == r.ThreadId);
                    var author = thread == null ? null : Store.FindUser(thread.UserId);
                    return new
                    {
                        r.Id,
                        r.ThreadId,
                        r.ReporterId,
                        r.Status,
                        r.CreatedAt,
                        r.ReviewedAt,
                        ThreadTitle = thread?.Title,
                        ThreadContent = thread?.Content,
                        AuthorId = thread?.UserId,
                        AuthorUsername = author?.Username
                    };
                })
                .ToList();
            return Ok(list);
        }
    }

    [HttpPost("reports/{id:int}/review")]
    public IActionResult Review(int id)
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        if (!IsAdmin) return StatusCode(403, new { message = "Administrator access required." });

        lock (Store.Gate)
        {
            var report = Store.Reports.FirstOrDefault(r => r.Id == id);
            if (report == null) return NotFound(new { message = "Report not found." });

            report.Status = "Reviewed";
            report.ReviewedAt = DateTime.UtcNow;

            var thread = Store.Threads.FirstOrDefault(t => t.Id == report.ThreadId);
            Store.AddBotLog("Moderator reviewed report #" + report.Id + ".");

            return Ok(new
            {
                message = "Report marked as reviewed.",
                report.Status,
                ownerUserId = thread?.UserId
            });
        }
    }
}
