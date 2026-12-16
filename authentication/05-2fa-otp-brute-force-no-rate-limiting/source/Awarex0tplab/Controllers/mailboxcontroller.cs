using AwarexOtpLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/mailbox")]
public class MailboxController : ControllerBase
{
    // Demo mailbox for the player's own account only.
    private const string PlayerEmail = "player@university.test";

    private readonly DemoEmailService _emailService;

    public MailboxController(DemoEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Inbox()
    {
        var messages = _emailService.GetInbox(PlayerEmail)
            .Select(m => new
            {
                to = m.Recipient,
                subject = m.Subject,
                body = m.Body,
                sentAt = m.SentAt
            });

        return Ok(new { mailbox = PlayerEmail, messages });
    }
}
