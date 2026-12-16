using System.Collections.Concurrent;

namespace AwarexOtpLab.Services;

public class DemoEmailService
{
    private readonly ConcurrentQueue<DemoEmail>
        _messages = new();

    public void SendOtp(string email, string otp)
    {
        _messages.Enqueue(new DemoEmail
        {
            Recipient = email,
            Subject = "University Verification Code",
            Body = $"Your verification code is {otp}",
            SentAt = DateTime.UtcNow
        });
    }

    public List<DemoEmail> GetInbox(string email)
    {
        return _messages
            .Where(m => m.Recipient.Equals(email, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.SentAt)
            .Take(10)
            .ToList();
    }
}

public class DemoEmail
{
    public string Recipient { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime SentAt { get; set; }
}