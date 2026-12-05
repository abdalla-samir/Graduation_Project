using System.Collections.Concurrent;
using TheVerificationTrap.Data;
using TheVerificationTrap.Models;

namespace TheVerificationTrap.Services;

public class LabSession
{
    public string SessionId { get; set; } = "";
    public int UserId { get; set; }
    public bool IsAdminBot { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public class SessionStore
{
    private readonly ConcurrentDictionary<string, LabSession> sessions = new();

    public LabSession Create(User user, int minutes)
    {
        var session = new LabSession
        {
            SessionId = Guid.NewGuid().ToString("N"),
            UserId = user.Id,
            IsAdminBot = user.IsBotAccount,
            ExpiresAt = DateTime.UtcNow.AddMinutes(minutes)
        };
        sessions[session.SessionId] = session;
        return session;
    }

    public LabSession? Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (!sessions.TryGetValue(id, out var s)) return null;
        if (s.ExpiresAt <= DateTime.UtcNow)
        {
            sessions.TryRemove(id, out _);
            return null;
        }
        return s;
    }

    public void Remove(string id) => sessions.TryRemove(id, out _);
}

public class SessionMiddleware
{
    public const string CookieName = "lab_session";
    private readonly RequestDelegate next;

    public SessionMiddleware(RequestDelegate next) => this.next = next;

    public async Task Invoke(HttpContext context, SessionStore sessions, LabDataStore store)
    {
        if (context.Request.Cookies.TryGetValue(CookieName, out var id))
        {
            var session = sessions.Get(id);
            if (session != null)
            {
                var user = store.FindUser(session.UserId);
                if (user != null)
                {
                    context.Items["lab.session"] = session;
                    context.Items["lab.user"] = user;
                }
            }
        }
        await next(context);
    }
}
