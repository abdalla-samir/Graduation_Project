using Xunit;
using AwarexCouponLab.Models;
using AwarexCouponLab.Services;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Tests;

public class CartTests
{
    private readonly CartService _service;
    private readonly LabSession _session;

    public CartTests()
    {
        var data = new LabData();

        _service = new CartService(data);
        _session = new LabSession();
    }

    [Fact]
    public void AddValidProduct_ShouldSucceed()
    {
        var result = _service.AddItem(
            _session, 1, 2);

        Assert.True(result);
        Assert.Single(_session.Cart.Items);
        Assert.Equal(699.98m, _session.Cart.Total);
    }

    [Fact]
    public void AddInvalidProduct_ShouldFail()
    {
        var result = _service.AddItem(
            _session, 999, 1);

        Assert.False(result);
        Assert.Empty(_session.Cart.Items);
    }

    [Fact]
    public void AddInvalidQuantity_ShouldFail()
    {
        var result = _service.AddItem(
            _session, 1, -1);

        Assert.False(result);
    }

    [Fact]
    public void UpdateQuantity_ShouldUpdateTotal()
    {
        _service.AddItem(_session, 1, 1);

        var result = _service.UpdateQuantity(
            _session, 1, 3);

        Assert.True(result);
        Assert.Equal(1049.97m, _session.Cart.Total);
    }

    [Fact]
    public void RemoveItem_ShouldEmptyCart()
    {
        _service.AddItem(_session, 1, 1);

        var result = _service.RemoveItem(
            _session, 1);

        Assert.True(result);
        Assert.Empty(_session.Cart.Items);
    }

    [Fact]
    public void ClearCart_ShouldResetTotal()
    {
        _service.AddItem(_session, 1, 2);

        _service.ClearCart(_session);

        Assert.Empty(_session.Cart.Items);
        Assert.Equal(0m, _session.Cart.Total);
    }
}