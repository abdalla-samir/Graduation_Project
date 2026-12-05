using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.DTOs;
using TheVerificationTrap.Models;
using TheVerificationTrap.Services;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/lab")]
public class LabController : LabControllerBase
{
    private readonly LabService lab;
    private readonly IConfiguration config;

    public LabController(LabService lab, IConfiguration config)
    {
        this.lab = lab;
        this.config = config;
    }

    [HttpGet("progress")]
    public IActionResult Progress()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        var p = Store.GetProgress(Me.Id);
        return Ok(new
        {
            p.Stage1Completed,
            p.Stage2Completed,
            p.Stage3Completed,
            p.FinalFlagUnlocked,
            p.UpdatedAt
        });
    }

    [HttpGet("vault")]
    public IActionResult Vault()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        var p = Store.GetProgress(Me.Id);
        if (!p.FinalFlagUnlocked)
            return StatusCode(403, new { message = "The vault is locked. Complete every stage of the challenge first." });

        XssEvent? adminEvent;
        lock (Store.Gate)
            adminEvent = Store.XssEvents
                .Where(e => e.StudentId == Me.Id && e.ExecutionContext == "admin" && e.Status == "triggered")
                .OrderByDescending(e => e.TriggeredAt)
                .FirstOrDefault();

        return Ok(new
        {
            flag = config["Lab:FinalFlag"],
            adminContextConfirmed = true,
            confirmedAt = adminEvent?.TriggeredAt
        });
    }

    [HttpPost("check-flag")]
    public IActionResult CheckFlag([FromForm] string flag)
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        var p = Store.GetProgress(Me.Id);
        if (!p.FinalFlagUnlocked)
            return Conflict(new { solved = false, message = "Complete every stage before submitting the flag." });

        var expected = config["Lab:FinalFlag"] ?? "";
        var solved = string.Equals((flag ?? "").Trim(), expected, StringComparison.Ordinal);
        return Ok(new { solved, message = solved ? "Challenge solved." : "That is not the flag." });
    }

    [HttpPost("xss/trigger")]
    public IActionResult Trigger([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] XssTriggerRequest? request)
    {
        var me = Me;
        var session = Session;
        if (me == null || session == null) return Unauthorized(new { message = "Not signed in." });

        if (Request.Headers["Origin"].Count > 0)
        {
            var origin = Request.Headers["Origin"].ToString();
            var expectedOrigin = $"{Request.Scheme}://{Request.Host}";
            if (!string.Equals(origin.TrimEnd('/'), expectedOrigin, StringComparison.OrdinalIgnoreCase))
                return StatusCode(403, new { recorded = false, message = "Unexpected origin." });
        }

        var source = string.IsNullOrWhiteSpace(request?.Source) ? "profile-email" : request!.Source!;
        var cutoff = DateTime.UtcNow.AddMinutes(-10);

        if (session.IsAdminBot)
        {
            var view = Store.LastView(session.SessionId, true);
            if (view == null || view.ViewedAt < cutoff)
                return Ok(new { recorded = false, context = "admin", message = "No recent profile visit." });

            XssEvent evt;
            bool awarded;
            lock (Store.Gate)
            {
                evt = new XssEvent
                {
                    Id = Store.NextEventId(),
                    LabSessionId = session.SessionId,
                    StudentId = view.ProfileUserId,
                    ExecutionContext = "admin",
                    Source = source,
                    Status = "triggered"
                };
                Store.XssEvents.Add(evt);
            }
            awarded = lab.CompleteStage3(view.ProfileUserId);

            return Ok(new
            {
                recorded = true,
                context = "admin",
                stageAwarded = awarded,
                eventId = evt.Id
            });
        }

        var ownView = Store.LastView(session.SessionId, false);
        if (ownView == null || ownView.ViewedAt < cutoff || ownView.ProfileUserId != me.Id)
            return Ok(new { recorded = false, context = "student", message = "No recent profile visit." });

        XssEvent studentEvent;
        lock (Store.Gate)
        {
            studentEvent = new XssEvent
            {
                Id = Store.NextEventId(),
                LabSessionId = session.SessionId,
                StudentId = me.Id,
                ExecutionContext = "student",
                Source = source,
                Status = "triggered"
            };
            Store.XssEvents.Add(studentEvent);
        }
        lab.CompleteStage2(me.Id);

        return Ok(new
        {
            recorded = true,
            context = "student",
            stageAwarded = Store.GetProgress(me.Id).Stage2Completed,
            eventId = studentEvent.Id
        });
    }

    [HttpGet("events")]
    public IActionResult Events()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });

        lock (Store.Gate)
        {
            var events = Store.XssEvents
                .Where(e => e.StudentId == Me.Id)
                .OrderByDescending(e => e.TriggeredAt)
                .Select(e => new { e.Id, e.ExecutionContext, e.Source, e.Status, e.TriggeredAt })
                .ToList();

            var log = Store.BotLog
                .OrderByDescending(l => l.CreatedAt)
                .Take(20)
                .Select(l => new { l.Message, l.CreatedAt })
                .ToList();

            return Ok(new { events, log });
        }
    }
}
