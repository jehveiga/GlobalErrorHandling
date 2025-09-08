using Ardalis.GuardClauses;
using FluentValidation;
using GlobalErrorHandling.Web.Dtos;
using Microsoft.AspNetCore.Mvc;
using ValidationException = GlobalErrorHandling.Web.Application.Common.Exceptions.ValidationException;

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
        //await _validator.ValidateAndThrowAsync(request); // This will throw a ValidationException if validation fails used GlobalExceptionHandler

        // Or manually check the result used in CustomExceptionHandler, will dependent of your necessity.
        FluentValidation.Results.ValidationResult validationResults = await _validator.ValidateAsync(request);

        if (!validationResults.IsValid)
        {
            List<FluentValidation.Results.ValidationFailure> failures = validationResults
                .Errors;

            throw new ValidationException(failures);
        }

        throw new NotFoundException("não encontrei", "oque não foi encontrado");

        // Your business logic here
        return Ok();
    }
}