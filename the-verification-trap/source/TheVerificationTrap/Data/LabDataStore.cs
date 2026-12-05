using TheVerificationTrap.Models;

namespace TheVerificationTrap.Data;

public class LabDataStore
{
    public readonly object Gate = new();

    public List<User> Users { get; } = new();
    public List<EmailVerificationToken> Tokens { get; } = new();
    public List<ForumThread> Threads { get; } = new();
    public List<ForumReport> Reports { get; } = new();
    public List<LabProgress> ProgressRecords { get; } = new();
    public List<XssEvent> XssEvents { get; } = new();
    public List<ProfileView> ProfileViews { get; } = new();
    public List<BotLogEntry> BotLog { get; } = new();

    private int userId = 1, tokenId = 1, threadId = 1, reportId = 1, eventId = 1, logId = 1;

    public int NextUserId() => userId++;
    public int NextTokenId() => tokenId++;
    public int NextThreadId() => threadId++;
    public int NextReportId() => reportId++;
    public int NextEventId() => eventId++;
    public int NextLogId() => logId++;

    public LabDataStore(IConfiguration config)
    {
        var admin = new User
        {
            Id = NextUserId(),
            Username = config["Lab:AdminUsername"] ?? "labadmin",
            Email = config["Lab:AdminEmail"] ?? "admin@awarex.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(config["Lab:AdminPassword"] ?? "Bot-Local-Only-2026!"),
            Role = "Admin",
            Bio = "Community moderator",
            IsEmailVerified = true,
            IsBotAccount = true
        };
        Users.Add(admin);

        var player = new User
        {
            Id = NextUserId(),
            Username = "player",
            Email = "player@awarex.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Player@1234"),
            Role = "User",
            Bio = "Web Security Student"
        };
        Users.Add(player);
        GetProgress(player.Id);

        var omar = new User
        {
            Id = NextUserId(),
            Username = "omar",
            Email = "omar@awarex.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Omar@1234"),
            Role = "User",
            Bio = "Computer Science, 4th year",
            IsEmailVerified = true
        };
        Users.Add(omar);
        GetProgress(omar.Id);

        Threads.Add(new ForumThread
        {
            Id = NextThreadId(),
            UserId = omar.Id,
            Title = "Study group for CS-401 Web Security",
            Content = "We meet every Tuesday in the library to go over the labs and past papers. Reply if you want to join.",
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        });
        Threads.Add(new ForumThread
        {
            Id = NextThreadId(),
            UserId = omar.Id,
            Title = "Library extended hours during finals",
            Content = "The main library is open until midnight from next week. Bring your student ID.",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        });
    }

    public User? FindUser(int id)
    {
        lock (Gate) return Users.FirstOrDefault(u => u.Id == id);
    }

    public User? FindUserByEmail(string email)
    {
        lock (Gate) return Users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public LabProgress GetProgress(int userId)
    {
        lock (Gate)
        {
            var p = ProgressRecords.FirstOrDefault(x => x.UserId == userId);
            if (p != null) return p;
            p = new LabProgress { UserId = userId };
            ProgressRecords.Add(p);
            return p;
        }
    }

    public void AddBotLog(string message)
    {
        lock (Gate)
        {
            BotLog.Add(new BotLogEntry { Id = NextLogId(), Message = message });
            if (BotLog.Count > 100) BotLog.RemoveAt(0);
        }
    }

    public void RecordProfileView(string sessionId, int viewerUserId, int profileUserId, bool isAdminBot)
    {
        lock (Gate)
        {
            ProfileViews.Add(new ProfileView
            {
                SessionId = sessionId,
                ViewerUserId = viewerUserId,
                ProfileUserId = profileUserId,
                IsAdminBot = isAdminBot
            });
            if (ProfileViews.Count > 300) ProfileViews.RemoveAt(0);
        }
    }

    public ProfileView? LastView(string sessionId, bool adminBotOnly)
    {
        lock (Gate)
        {
            return ProfileViews
                .Where(v => v.SessionId == sessionId && (!adminBotOnly || v.IsAdminBot))
                .OrderByDescending(v => v.ViewedAt)
                .FirstOrDefault();
        }
    }
}
