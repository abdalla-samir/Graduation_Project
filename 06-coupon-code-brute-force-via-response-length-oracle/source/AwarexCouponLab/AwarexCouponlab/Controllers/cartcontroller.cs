using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.Services;
using AwarexCouponLab.Models;
using AwarexCouponLab.Contracts;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;
    private readonly SessionService _sessionService;

    private const string CookieName = "AwarexLabSession";

    public CartController(
        CartService cartService,
        SessionService sessionService)
    {
        _cartService = cartService;
        _sessionService = sessionService;
    }

    [HttpGet]
    public IActionResult GetCart()
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            return Ok(CreateCartResponse(session));
        }
    }

    [HttpPost("add")]
    public IActionResult AddItem(
        [FromBody] AddCartItemRequest request)
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            var result = _cartService.AddItem(
                session,
                request.ProductId,
                request.Quantity
            );

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Invalid product or quantity"
                });
            }

            return Ok(CreateCartResponse(session));
        }
    }

    [HttpPut("items/{id:int}")]
    public IActionResult UpdateItem(
        int id,
        [FromBody] UpdateCartItemRequest request)
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            var result = _cartService.UpdateQuantity(
                session,
                id,
                request.Quantity
            );

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Invalid item or quantity"
                });
            }

            return Ok(CreateCartResponse(session));
        }
    }

    [HttpDelete("items/{id:int}")]
    public IActionResult RemoveItem(int id)
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            var result = _cartService.RemoveItem(
                session,
                id
            );

            if (!result)
            {
                return NotFound(new
                {
                    message = "Cart item not found"
                });
            }

            return Ok(CreateCartResponse(session));
        }
    }

    [HttpDelete("clear")]
    public IActionResult ClearCart()
    {
        var session = GetCurrentSession();

        if (session == null)
            return Unauthorized();

        lock (session)
        {
            _cartService.ClearCart(session);

            return Ok(CreateCartResponse(session));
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

    private static object CreateCartResponse(
        LabSession session)
    {
        var cart = session.Cart;

        return new
        {
            cart.Id,

            Items = cart.Items.Select(item => new
            {
                item.Id,
                item.ProductId,
                item.ProductName,
                item.UnitPrice,
                item.Quantity,
                item.Total
            }).ToList(),

            cart.AppliedCoupon,
            cart.DiscountPercentage,
            cart.Subtotal,
            cart.DiscountAmount,
            cart.Total
        };
    }
}