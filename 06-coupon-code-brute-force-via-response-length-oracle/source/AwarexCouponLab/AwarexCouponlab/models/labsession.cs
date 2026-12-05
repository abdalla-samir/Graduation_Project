namespace AwarexCouponLab.Models;

public class LabSession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? DisplayName { get; set; }

    public Cart Cart { get; set; } = new();

    public bool IsCompleted { get; set; }

    public int CouponAttempts { get; set; }

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }
}
