using Microsoft.AspNetCore.Mvc;
using ProductsApi1.Data;

namespace ProductsApi1;


[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("all")]
    public IActionResult GetProducts() => Ok(_context.Products.ToList());
}