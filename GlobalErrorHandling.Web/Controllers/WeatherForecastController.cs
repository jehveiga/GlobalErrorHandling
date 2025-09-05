using FluentValidation;
using GlobalErrorHandling.Web.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GlobalErrorHandling.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    private readonly IValidator<CreateUserRequest> _validator;
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(
        ILogger<WeatherForecastController> logger,
        IValidator<CreateUserRequest> validator)
    {
        _logger = logger;
        _validator = validator;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        throw new InvalidOperationException("Invalid Operation here");
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }

    // In your controller or service - IValidator<CreateUserRequest>
    [HttpPost()]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        await _validator.ValidateAndThrowAsync(request);

        // Your business logic here
        return Ok();
    }
}