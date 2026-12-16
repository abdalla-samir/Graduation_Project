namespace AwarexCouponLab.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SessionId { get; set; }

    public List<CartItem> Items { get; set; } = new();

    public decimal Subtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal Total { get; set; }

    public string? AppliedCoupon { get; set; }

    public string? Flag { get; set; }

    public string Status { get; set; } = "Completed";

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;
}
