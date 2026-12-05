namespace AWAREX_XSS_Lab.Data;

public class LabSession
{
    public string SessionId { get; set; } = "";
    public int UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public class SessionData
{
    public List<LabSession> Sessions { get; } = new();
}
