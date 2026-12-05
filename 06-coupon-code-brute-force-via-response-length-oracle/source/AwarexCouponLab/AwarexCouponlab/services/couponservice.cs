using AwarexCouponLab.Models;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Services;

public class CouponResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
}

public class CouponService
{
    private readonly LabData _data;

    public CouponService(LabData data)
    {
        _data = data;
    }

    public object GetPublicOffers()
    {
        return _data.Coupons
            .Where(c =>
                !c.IsInternal &&
                c.IsActive &&
                (!c.ExpiresAt.HasValue ||
                 c.ExpiresAt.Value > DateTime.UtcNow))
            .Select(c => new
            {
                c.Code,
                c.DiscountPercentage
            })
            .ToList();
    }

    public CouponResult ApplyCoupon(
        LabSession session,
        string code)
    {
        lock (session)
        {
            if (session.Cart.Items.Count == 0)
            {
                return new CouponResult
                {
                    Message = "Your cart is empty. Add a product before applying a coupon code."
                };
            }

            session.CouponAttempts++;

            if (string.IsNullOrWhiteSpace(code))
            {
                return new CouponResult
                {
                    Message = "Please enter a coupon code before applying."
                };
            }

            var coupon = _data.Coupons
                .FirstOrDefault(c =>
                    string.Equals(
                        c.Code,
                        code.Trim(),
                        StringComparison.OrdinalIgnoreCase));

            if (coupon == null)
            {
                return new CouponResult
                {
                    Message = "Sorry, this coupon code is not valid. Please check the spelling and try again."
                };
            }

            if (!coupon.IsActive)
            {
                return new CouponResult
                {
                    Message = "This coupon is currently unavailable."
                };
            }

            if (coupon.ExpiresAt.HasValue &&
                coupon.ExpiresAt.Value <= DateTime.UtcNow)
            {
                return new CouponResult
                {
                    Message = "This coupon has expired."
                };
            }

            session.Cart.AppliedCoupon = coupon.Code;

            session.Cart.DiscountPercentage =
                coupon.DiscountPercentage;

            return new CouponResult
            {
                Success = true,
                Message = "Coupon applied successfully."
            };
        }
    }

    public void RemoveCoupon(LabSession session)
    {
        lock (session)
        {
            session.Cart.AppliedCoupon = null;
            session.Cart.DiscountPercentage = 0;
        }
    }
}
