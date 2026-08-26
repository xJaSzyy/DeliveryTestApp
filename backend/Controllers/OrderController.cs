using backend.Contexts;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public class OrderController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<OrderController> _logger;

    public OrderController(ApplicationDbContext dbContext, ILogger<OrderController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpGet("order/{id}")]
    public ActionResult<Order> GetOrderById(int id)
    {
        var order = _dbContext.Orders.FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }
}