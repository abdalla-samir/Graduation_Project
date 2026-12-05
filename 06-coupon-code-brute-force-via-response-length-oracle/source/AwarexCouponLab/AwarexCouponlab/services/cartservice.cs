using AwarexCouponLab.Models;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Services;

public class CartService
{
    private readonly LabData _data;

    public CartService(LabData data)
    {
        _data = data;
    }

    public Cart GetCart(LabSession session)
    {
        return session.Cart;
    }

    public bool AddItem(
        LabSession session,
        int productId,
        int quantity)
    {
        if (quantity < 1 || quantity > 100)
            return false;

        var product = _data.Products
            .FirstOrDefault(p => p.Id == productId);

        if (product == null)
            return false;

        lock (session)
        {
            var cart = session.Cart;

            var existingItem = cart.Items
                .FirstOrDefault(
                    i => i.ProductId == productId);

            if (existingItem != null)
            {
                if (existingItem.Quantity + quantity > 100)
                    return false;

                existingItem.Quantity += quantity;
            }
            else
            {
                int nextId = cart.Items.Count == 0
                    ? 1
                    : cart.Items.Max(i => i.Id) + 1;

                cart.Items.Add(new CartItem
                {
                    Id = nextId,
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity
                });
            }

            return true;
        }
    }

    public bool UpdateQuantity(
        LabSession session,
        int itemId,
        int quantity)
    {
        if (quantity < 1 || quantity > 100)
            return false;

        lock (session)
        {
            var item = session.Cart.Items
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
                return false;

            item.Quantity = quantity;

            return true;
        }
    }

    public bool RemoveItem(
        LabSession session,
        int itemId)
    {
        lock (session)
        {
            var item = session.Cart.Items
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
                return false;

            session.Cart.Items.Remove(item);

            if (session.Cart.Items.Count == 0)
            {
                session.Cart.AppliedCoupon = null;
                session.Cart.DiscountPercentage = 0;
            }

            return true;
        }
    }

    public void ClearCart(LabSession session)
    {
        lock (session)
        {
            session.Cart.Items.Clear();
            session.Cart.AppliedCoupon = null;
            session.Cart.DiscountPercentage = 0;
        }
    }
}