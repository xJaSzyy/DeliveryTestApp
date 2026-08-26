using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public class TestController : ControllerBase
{
    [HttpGet("test/get")]
    public TestModel Test()
    {
        return new TestModel()
        {
            Id = 0,
            Name = "Zero"
        };
    }
}