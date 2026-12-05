using AwarexOtpLab.Models;
using AwarexOtpLab.LabStorage;
using AwarexOtpLab.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace AwarexOtpLab.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LabData _data;
    private readonly OtpService _otpService;
    private readonly DemoEmailService _emailService;

    public AuthController(
        LabData data,
        OtpService otpService,
        DemoEmailService emailService)
    {
        _data = data;
        _otpService = otpService;
        _emailService = emailService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var student = _data.Students.FirstOrDefault(
            s => s.Username == request.Username);

        if (student == null)
            return Unauthorized("Invalid credentials");

        var hasher = new PasswordHasher<Student>();

        var result = hasher.VerifyHashedPassword(
            student,
            student.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid credentials");

        var expiration = _otpService.GetExpiration();

        var session = new LoginSession
        {
            SessionId = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32)),
            StudentId = student.Id,
            PendingMfa = true,
            ExpiresAt = expiration
        };

        var otp = _otpService.GenerateOtp();

        var otpRecord = new OtpRecord
        {
            Code = otp,
            ExpiresAt = expiration,
            IsUsed = false
        };

        _data.Sessions[session.SessionId] = session;

        _data.OtpRecords[session.SessionId] = otpRecord;

        _emailService.SendOtp(student.Email, otp);

        return Ok(new
        {
            sessionId = session.SessionId,
            pendingMfa = true,
            expiresIn = 300,
            message = "Verification code sent to your email"
        });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}