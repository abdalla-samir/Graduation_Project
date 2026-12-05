using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.DTOs;
using TheVerificationTrap.Models;
using TheVerificationTrap.Services;

namespace TheVerificationTrap.Controllers;

[ApiController]
[Route("api/email")]
public class EmailController : LabControllerBase
{
    private readonly LabService lab;
    private readonly IConfiguration config;

    public EmailController(LabService lab, IConfiguration config)
    {
        this.lab = lab;
        this.config = config;
    }

    private int Delay(string key, int fallback) =>
        int.TryParse(config[key], out var ms) ? ms : fallback;

    [HttpGet("status")]
    public IActionResult Status()
    {
        if (Me == null) return Unauthorized(new { message = "Not signed in." });
        return Ok(new
        {
            Me.Email,
            Me.IsEmailVerified,
            accountStatus = AccountStatus(Me)
        });
    }

    [HttpPost("change")]
    public async Task<IActionResult> Change([FromBody] ChangeEmailRequest request)
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        var newEmail = request.NewEmail.Trim();
        if (newEmail.Length == 0)
            return BadRequest(new { message = "Enter a new email address." });

        EmailVerificationToken startToken;
        lock (Store.Gate)
        {
            if (Store.Users.Any(u => u.Id != me.Id && u.Email.Equals(newEmail, StringComparison.OrdinalIgnoreCase)))
                return BadRequest(new { message = "Email is already in use." });

            startToken = new EmailVerificationToken
            {
                Id = Store.NextTokenId(),
                UserId = me.Id,
                Email = me.Email,
                Token = Guid.NewGuid().ToString("N"),
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };
            Store.Tokens.Add(startToken);

            Store.AddBotLog("Email change started for user #" + me.Id + ".");
        }

        await Task.Delay(Delay("Lab:EmailChangeDelayMs", 2000));

        lock (Store.Gate)
        {
            me.Email = newEmail;
            me.IsEmailVerified = false;
            Store.AddBotLog("Email change committed for user #" + me.Id + ".");
        }

        return Ok(new
        {
            message = "We sent a verification link to your new email address.",
            email = newEmail,
            isEmailVerified = false,
            accountStatus = "PendingVerification"
        });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyEmailRequest request)
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        EmailVerificationToken? token;
        string validatedEmail;

        lock (Store.Gate)
        {
            token = Store.Tokens.FirstOrDefault(t =>
                t.UserId == me.Id &&
                t.Token == request.Token &&
                !t.IsUsed &&
                t.ExpiresAt > DateTime.UtcNow);

            if (token == null)
                return BadRequest(new { message = "This verification link is invalid or has expired." });

            validatedEmail = me.Email;
            if (!token.Email.Equals(validatedEmail, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "This verification link is invalid or has expired." });
        }

        await Task.Delay(Delay("Lab:EmailVerifyDelayMs", 2600));

        bool raceWon;
        lock (Store.Gate)
        {
            raceWon = !me.Email.Equals(validatedEmail, StringComparison.OrdinalIgnoreCase);

            token.IsUsed = true;
            me.IsEmailVerified = true;
        }

        if (raceWon)
        {
            lab.CompleteStage1(me.Id);
            lock (Store.Gate)
            {
                Store.AddBotLog("Verification token for the previous address was applied to a different address (user #" + me.Id + ").");
            }
        }

        return Ok(new
        {
            message = "Your email address is verified.",
            email = me.Email,
            isEmailVerified = true,
            accountStatus = "Active"
        });
    }

    [HttpPost("resend")]
    public IActionResult Resend()
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        lock (Store.Gate)
        {
            Store.Tokens.Add(new EmailVerificationToken
            {
                Id = Store.NextTokenId(),
                UserId = me.Id,
                Email = me.Email,
                Token = Guid.NewGuid().ToString("N"),
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            });
        }

        return Ok(new { message = "A new verification email was sent." });
    }

    [HttpGet("/api/mailbox")]
    public IActionResult Mailbox()
    {
        var me = Me;
        if (me == null) return Unauthorized(new { message = "Not signed in." });

        lock (Store.Gate)
        {
            var items = Store.Tokens
                .Where(t => t.UserId == me.Id)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new
                {
                    t.Token,
                    t.Email,
                    t.IsUsed,
                    t.CreatedAt,
                    t.ExpiresAt,
                    expired = t.ExpiresAt <= DateTime.UtcNow
                })
                .ToList();

            return Ok(items);
        }
    }
}
