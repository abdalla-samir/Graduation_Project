using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.Services;
using AwarexCouponLab.Models;
using AwarexCouponLab.Contracts;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("api")]
public class CouponController : ControllerBase
{
    private readonly CouponService _couponService;
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public CouponController(
        CouponService couponService,
        SessionService sessionService)
    {
        _couponService = couponService;
        _sessionService = sessionService;
    }

    [HttpGet("offers")]
    public IActionResult GetOffers()
    {
        return Ok(_couponService.GetPublicOffers());
    }

    [HttpPost("apply-coupon")]
    public IActionResult ApplyCoupon(
        [FromBody] ApplyCouponRequest request)
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            var result = _couponService.ApplyCoupon(
                session,
                request.Code
            );

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message,
                appliedCoupon = session.Cart.AppliedCoupon,
                discountPercentage =
                    session.Cart.DiscountPercentage,
                subtotal = session.Cart.Subtotal,
                discountAmount = session.Cart.DiscountAmount,
                total = session.Cart.Total
            });
        }
    }

    [HttpDelete("remove-coupon")]
    public IActionResult RemoveCoupon()
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            _couponService.RemoveCoupon(session);

            return Ok(new
            {
                success = true,
                message = "Coupon removed successfully",
                appliedCoupon = session.Cart.AppliedCoupon,
                discountPercentage =
                    session.Cart.DiscountPercentage,
                subtotal = session.Cart.Subtotal,
                discountAmount = session.Cart.DiscountAmount,
                total = session.Cart.Total
            });
        }
    }

    private LabSession? GetCurrentSession()
    {
        if (!Request.Cookies.TryGetValue(
            CookieName, out var value))
        {
            return null;
        }

        if (!Guid.TryParse(value, out var sessionId))
            return null;

        return _sessionService.GetSession(sessionId);
    }
}
