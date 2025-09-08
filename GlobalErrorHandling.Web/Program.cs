using FluentValidation;
using GlobalErrorHandling.Web.Dtos;
using GlobalErrorHandling.Web.Handlers;
using GlobalErrorHandling.Web.Validators;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Adds services for using Problem Details format
// Se tiver usando IProblemDetailsService precisa está registrado no container de serviço
builder.Services.AddProblemDetails(configure =>
{
    // Para adicionar opções adicionais na criação do Problem Details Result
    configure.CustomizeProblemDetails = context =>
    {
        _ = context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
    };
});

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true; // Optional: for query strings
});

#region CustomExceptionHandlerRegistration

// Registers a global exception handler
//builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

// Using a custom exception handler - (My Preference)
//builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Using a custom exception handler with a dictionary of exception types and handlers
builder.Services.AddExceptionHandler<CustomExceptionHandler>();

#endregion CustomExceptionHandlerRegistration

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IValidator<CreateUserRequest>, CreateUserRequestValidator>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.UseHttpsRedirection();

#region Exceptions Middleware Registration

//app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
//app.UseMiddleware<GlobalExceptionHandlerMiddleware2>();

#endregion Exceptions Middleware Registration

app.UseAuthorization();

app.MapControllers();

// Converts unhandled exceptions into Problem Details responses
app.UseExceptionHandler();

// Returns the Problem Details response for (empty) non-successful responses (Joker)
app.UseStatusCodePages();

await app.RunAsync();