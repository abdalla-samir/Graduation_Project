namespace TheVerificationTrap.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
    public string Bio { get; set; } = "Web Security Student";
    public bool IsEmailVerified { get; set; }
    public bool IsBotAccount { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class EmailVerificationToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Email { get; set; } = "";
    public string Token { get; set; } = "";
    public bool IsUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
}

public class ForumThread
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ForumReport
{
    public int Id { get; set; }
    public int ThreadId { get; set; }
    public int ReporterId { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}

public class LabProgress
{
    public int UserId { get; set; }
    public bool Stage1Completed { get; set; }
    public bool Stage2Completed { get; set; }
    public bool Stage3Completed { get; set; }
    public bool FinalFlagUnlocked { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class XssEvent
{
    public int Id { get; set; }
    public string LabSessionId { get; set; } = "";
    public int StudentId { get; set; }
    public string ExecutionContext { get; set; } = "";
    public string Source { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
}

public class ProfileView
{
    public string SessionId { get; set; } = "";
    public int ViewerUserId { get; set; }
    public int ProfileUserId { get; set; }
    public bool IsAdminBot { get; set; }
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}

public class BotLogEntry
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
