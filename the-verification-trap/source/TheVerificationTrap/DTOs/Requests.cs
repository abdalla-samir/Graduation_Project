using System.ComponentModel.DataAnnotations;

namespace TheVerificationTrap.DTOs;

public class RegisterRequest
{
    [Required, MinLength(3), MaxLength(40)]
    public string Username { get; set; } = "";

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public class ChangeEmailRequest
{
    [Required, MaxLength(500)]
    public string NewEmail { get; set; } = "";
}

public class VerifyEmailRequest
{
    [Required]
    public string Token { get; set; } = "";
}

public class CreateThreadRequest
{
    [Required, MinLength(3), MaxLength(120)]
    public string Title { get; set; } = "";

    [Required, MinLength(1), MaxLength(4000)]
    public string Content { get; set; } = "";
}

public class CreateReportRequest
{
    [Range(1, int.MaxValue)]
    public int ThreadId { get; set; }
}

public class XssTriggerRequest
{
    public string? Source { get; set; }
}

public class FlagRequest
{
    public string Flag { get; set; } = "";
}
