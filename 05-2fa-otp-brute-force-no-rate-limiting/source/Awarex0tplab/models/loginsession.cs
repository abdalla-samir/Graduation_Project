namespace AwarexOtpLab.Models;

public class LoginSession
{
    public string SessionId { get; set; } = "";
    public int StudentId { get; set; }
    public bool PendingMfa { get; set; } = true;
    public DateTime ExpiresAt { get; set; }
}