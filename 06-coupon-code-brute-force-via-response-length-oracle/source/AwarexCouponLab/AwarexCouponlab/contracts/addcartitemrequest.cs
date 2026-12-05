using System.ComponentModel.DataAnnotations;

namespace AwarexCouponLab.Contracts;

public class AddCartItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}