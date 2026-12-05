using AwarexCouponLab.Models;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Services;

public class CheckoutService
{
    private readonly LabData _data;

    public CheckoutService(LabData data)
    {
        _data = data;
    }

    public Order? Checkout(LabSession session)
    {
        lock (session)
        {
            var cart = session.Cart;

            if (cart.Items.Count == 0)
                return null;

            if (cart.AppliedCoupon != null)
            {
                var coupon = _data.Coupons
                    .FirstOrDefault(c =>
                        c.Code == cart.AppliedCoupon);

                if (coupon == null ||
                    !coupon.IsActive ||
                    (coupon.ExpiresAt.HasValue &&
                     coupon.ExpiresAt.Value <= DateTime.UtcNow))
                {
                    return null;
                }

                cart.DiscountPercentage =
                    coupon.DiscountPercentage;
            }
            else
            {
                cart.DiscountPercentage = 0;
            }

            var order = new Order
            {
                SessionId = session.Id,

                Items = cart.Items.Select(item =>
                    new CartItem
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity
                    }).ToList(),

                Subtotal = cart.Subtotal,

                DiscountAmount = cart.DiscountAmount,

                Total = cart.Total,

                AppliedCoupon = cart.AppliedCoupon,

                Flag = cart.DiscountPercentage >= 90
                    ? LabData.Flag
                    : null,

                Status = "Completed",

                CreatedAt = DateTime.UtcNow
            };

            if (!_data.Orders.TryAdd(order.Id, order))
                return null;

            session.Cart = new Cart();
            session.IsCompleted = true;
            session.CompletedAt ??= DateTime.UtcNow;

            return order;
        }
    }

    public Order? GetOrder(
        LabSession session,
        Guid orderId)
    {
        if (!_data.Orders.TryGetValue(
            orderId, out var order))
        {
            return null;
        }

        if (order.SessionId != session.Id)
            return null;

        return order;
    }

    public List<Order> GetOrders(LabSession session)
    {
        return _data.Orders.Values
            .Where(o => o.SessionId == session.Id)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();
    }
}
