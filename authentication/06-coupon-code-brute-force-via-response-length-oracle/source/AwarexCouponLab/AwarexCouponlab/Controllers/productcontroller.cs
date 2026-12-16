using Microsoft.AspNetCore.Mvc;
using AwarexCouponLab.LabStorage;

namespace AwarexCouponLab.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly LabData _data;

    public ProductController(LabData data)
    {
        _data = data;
    }

    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(_data.Products);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetProduct(int id)
    {
        var product = _data.Products
            .FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Product not found"
            });
        }

        return Ok(product);
    }
}