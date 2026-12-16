using System.ComponentModel.DataAnnotations;

namespace AwarexCouponLab.Contracts;

public class UpdateCartItemRequest
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}