using backend.Contexts;
using backend.Models.Order;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

    [HttpGet("order")]
    public ActionResult GetOrders()
    {
        var orders = _dbContext.Orders
            .Include(o => o.SenderCity)
            .Include(o => o.RecipientCity)
            .ToList();
        
        return Ok(orders);
    }
    
    [HttpGet("order/{id:int}")]
    public ActionResult GetOrderById(int id)
    {
        var order = _dbContext.Orders
            .Include(o => o.SenderCity)
            .Include(o => o.RecipientCity)
            .FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            _logger.LogInformation($"Заказ с id {id} не найден");
            return NotFound();
        }

        return Ok(order);
    }
    
    [HttpPost("order")]
    public async Task<ActionResult> AddOrder(OrderAddModel model)
    {
        if (model.LoadPickupDate < DateTimeOffset.Now)
        {
            return BadRequest("Дата забора груза не может быть в прошлом");
        }
        
        var orderToAdd = new Order
        {
            Number = $"{Guid.NewGuid():N}"[..6],
            SenderCityId = model.SenderCityId,
            SenderAddress = model.SenderAddress,
            RecipientCityId = model.RecipientCityId,
            RecipientAddress = model.RecipientAddress,
            LoadWeight = model.LoadWeight,
            LoadPickupDate = model.LoadPickupDate,
        };
        
        _dbContext.Orders.Add(orderToAdd);
        await _dbContext.SaveChangesAsync();
        
        await _dbContext.Entry(orderToAdd)
            .Reference(o => o.SenderCity)
            .LoadAsync();

        await _dbContext.Entry(orderToAdd)
            .Reference(o => o.RecipientCity)
            .LoadAsync();

        return Ok(orderToAdd);
    }

    [HttpPut("order")]
    public async Task<ActionResult> UpdateOrder(OrderUpdateModel model)
    {
        var order = _dbContext.Orders.FirstOrDefault(o => o.Id == model.Id);

        if (order == null)
        {
            _logger.LogInformation($"Заказ с id {model.Id} не найден");
            return NotFound();
        }

        order.SenderCityId = model.SenderCityId ?? order.SenderCityId;
        order.SenderAddress = model.SenderAddress ?? order.SenderAddress;
        order.RecipientCityId = model.RecipientCityId ?? order.RecipientCityId;
        order.RecipientAddress = model.RecipientAddress ?? order.RecipientAddress;
        order.LoadWeight = model.LoadWeight ?? order.LoadWeight;
        order.LoadPickupDate = model.LoadPickupDate ?? order.LoadPickupDate;

        _dbContext.Orders.Update(order);
        await _dbContext.SaveChangesAsync();

        return Ok(order);
    }
    
    [HttpDelete("order")]
    public async Task<ActionResult> DeleteOrder(OrderDeleteModel model)
    {
        var order = _dbContext.Orders.FirstOrDefault(o => o.Id == model.Id);

        if (order == null)
        {
            _logger.LogInformation($"Заказ с id {model.Id} не найден");
            return NotFound();
        }

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync();

        return Ok(order);
    }
}