using backend.Contexts;
using backend.Models.City;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public class CityController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<CityController> _logger;

    public CityController(ApplicationDbContext dbContext, ILogger<CityController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpGet("city")]
    public ActionResult GetCities()
    {
        var cities = _dbContext.Cities.ToList();
        
        return Ok(cities);
    }
    
    [HttpGet("city/{id}")]
    public ActionResult GetCityById(int id)
    {
        var city = _dbContext.Cities.FirstOrDefault(o => o.Id == id);

        if (city == null)
        {
            return NotFound();
        }

        return Ok(city);
    }
    
    [HttpPost("city")]
    public async Task<ActionResult> AddCity(CityAddModel model)
    {
        var cityToAdd = new City
        {
            Name = model.Name
        };
        
        _dbContext.Cities.Add(cityToAdd);
        await _dbContext.SaveChangesAsync();
        
        return Ok(cityToAdd);
    }

    [HttpPut("city")]
    public async Task<ActionResult> UpdateCity(CityUpdateModel model)
    {
        var city = _dbContext.Cities.FirstOrDefault(o => o.Id == model.Id);

        if (city == null)
        {
            return NotFound();
        }

        city.Name = model.Name ?? city.Name;

        _dbContext.Cities.Update(city);
        await _dbContext.SaveChangesAsync();

        return Ok(city);
    }
    
    [HttpDelete("city")]
    public async Task<ActionResult> DeleteCity(CityDeleteModel model)
    {
        var city = _dbContext.Cities.FirstOrDefault(o => o.Id == model.Id);

        if (city == null)
        {
            return NotFound();
        }

        _dbContext.Cities.Remove(city);
        await _dbContext.SaveChangesAsync();

        return Ok(city);
    }
}