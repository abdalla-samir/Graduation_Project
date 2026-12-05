using AwarexCouponLab.Models;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Services;

public class SessionService
{
    private readonly LabData _data;

    public SessionService(LabData data)
    {
        _data = data;
    }

    public LabSession CreateSession()
    {
        var session = new LabSession();

        _data.Sessions.TryAdd(
            session.Id,
            session
        );

        return session;
    }

    public LabSession? GetSession(Guid sessionId)
    {
        _data.Sessions.TryGetValue(
            sessionId,
            out var session
        );

        return session;
    }

    public bool DeleteSession(Guid sessionId)
    {
        return _data.Sessions.TryRemove(
            sessionId,
            out _
        );
    }
}