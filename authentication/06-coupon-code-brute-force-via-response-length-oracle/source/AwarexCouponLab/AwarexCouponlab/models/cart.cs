using System.Linq;

namespace AwarexCouponLab.Models;

public class Cart
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public List<CartItem> Items { get; set; } = new();

    public string? AppliedCoupon { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal Subtotal =>
        Items.Sum(item => item.Total);

    public decimal DiscountAmount =>
        Math.Round(
            Subtotal * DiscountPercentage / 100,
            2
        );

    public decimal Total =>
        Subtotal - DiscountAmount;
}