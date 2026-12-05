using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.Bot;
using TheVerificationTrap.DTOs;
using TheVerificationTrap.Models;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/forum")]
public class ForumController : LabControllerBase
{
    private readonly AdminBotQueue botQueue;

    public ForumController(AdminBotQueue botQueue) => this.botQueue = botQueue;

    private object ThreadShape(ForumThread t)
    {
        var author = Store.FindUser(t.UserId);
        return new
        {
            t.Id,
            t.Title,
            t.Content,
            t.CreatedAt,
            t.UserId,
            Username = author?.Username ?? "unknown"
        };
    }

    [HttpGet("threads")]
    public IActionResult Threads()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        lock (Store.Gate)
        {
            var list = Store.Threads
                .OrderByDescending(t => t.CreatedAt)
                .Select(ThreadShape)
                .ToList();
            return Ok(list);
        }
    }

    [HttpGet("threads/{id:int}")]
    public IActionResult Thread(int id)
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        lock (Store.Gate)
        {
            var t = Store.Threads.FirstOrDefault(x => x.Id == id);
            if (t == null) return NotFound(new { message = "Thread not found." });
            return Ok(ThreadShape(t));
        }
    }

    [HttpPost("threads")]
    public IActionResult Create([FromBody] CreateThreadRequest request)
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        var thread = new ForumThread
        {
            Id = Store.NextThreadId(),
            UserId = me.Id,
            Title = request.Title.Trim(),
            Content = request.Content.Trim()
        };
        lock (Store.Gate) Store.Threads.Add(thread);

        return Ok(ThreadShape(thread));
    }

    [HttpPost("reports")]
    public IActionResult Report([FromBody] CreateReportRequest request)
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        ForumReport report;
        lock (Store.Gate)
        {
            var thread = Store.Threads.FirstOrDefault(t => t.Id == request.ThreadId);
            if (thread == null) return NotFound(new { message = "Thread not found." });

            report = new ForumReport
            {
                Id = Store.NextReportId(),
                ThreadId = thread.Id,
                ReporterId = me.Id
            };
            Store.Reports.Add(report);
            Store.AddBotLog("New report #" + report.Id + " submitted for moderator review.");
        }

        botQueue.Enqueue(report.Id);

        return Ok(new
        {
            message = "Report submitted. A moderator will review the thread shortly.",
            reportId = report.Id,
            report.Status
        });
    }
}
