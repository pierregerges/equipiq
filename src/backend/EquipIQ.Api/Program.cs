using System.Text.Json.Serialization;
using EquipIQ.Api.ErrorHandling;
using EquipIQ.Application;
using EquipIQ.Application.Common.Behaviors;
using EquipIQ.Infrastructure.Sql;

using Mediator;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())); 

builder.Services.AddOpenApi();

// --- NEW: EquipIQ services ---
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddMediator((MediatorOptions options) =>
{
    // Scoped, because the handlers use the database, which lives for one request.
    options.ServiceLifetime = ServiceLifetime.Scoped;

    // The first one listed runs first (outermost): logging wraps validation,
    // so a rejected request is logged too.
    options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
});
// --- end of new code ---

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();