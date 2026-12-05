namespace AwarexOtpLab.Models;

public class OtpRecord
{
    public string Code { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
}