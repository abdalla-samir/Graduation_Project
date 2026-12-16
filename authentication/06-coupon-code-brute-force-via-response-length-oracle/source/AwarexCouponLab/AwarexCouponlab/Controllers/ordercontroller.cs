using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.Services;
using AwarexCouponLab.Models;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("api")]
public class OrderController : ControllerBase
{
    private readonly CheckoutService _checkoutService;
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public OrderController(
        CheckoutService checkoutService,
        SessionService sessionService)
    {
        _checkoutService = checkoutService;
        _sessionService = sessionService;
    }

    [HttpPost("checkout")]
    public IActionResult Checkout()
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        var order = _checkoutService.Checkout(session);

        if (order == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Checkout could not be completed"
            });
        }

        return Ok(new
        {
            success = true,
            message = "Order completed successfully",
            order = CreateOrderResponse(order)
        });
    }

    [HttpGet("orders")]
    public IActionResult GetOrders()
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        var orders = _checkoutService.GetOrders(session);

        return Ok(
            orders.Select(CreateOrderSummary).ToList()
        );
    }

    [HttpGet("orders/{id:guid}")]
    public IActionResult GetOrder(Guid id)
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        var order = _checkoutService.GetOrder(
            session, id);

        if (order == null)
        {
            return NotFound(new
            {
                message = "Order not found"
            });
        }

        return Ok(CreateOrderResponse(order));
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

    private static object CreateOrderResponse(Order order)
    {
        return new
        {
            order.Id,
            order.Items,
            order.Subtotal,
            order.DiscountAmount,
            order.Total,
            order.AppliedCoupon,
            order.Status,
            order.CreatedAt,
            order.Flag
        };
    }

    private static object CreateOrderSummary(Order order)
    {
        return new
        {
            order.Id,
            order.Subtotal,
            order.DiscountAmount,
            order.Total,
            order.AppliedCoupon,
            order.Status,
            order.CreatedAt
        };
    }
}
