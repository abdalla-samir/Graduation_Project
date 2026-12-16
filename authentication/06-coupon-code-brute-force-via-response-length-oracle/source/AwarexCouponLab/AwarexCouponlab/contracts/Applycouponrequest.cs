using System.ComponentModel.DataAnnotations;

namespace AwarexCouponLab.Contracts;

public class ApplyCouponRequest
{
    [Required]
    [StringLength(50)]
    public string Code { get; set; } = "";
}