using BuildingBlocks.Behaviors;
using BuildingBlocks.Exceptions.Handler;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

var assembly = typeof(Program).Assembly;

builder.Services.AddCors();

//setup
builder.Services.AddCors();

builder.Services.AddMediatR(
    config =>
    {
        config.RegisterServicesFromAssembly(assembly);
        config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        config.AddOpenBehavior(typeof(LoggingBehavior<,>));
    }

);
builder.Services.AddCarter();

builder.Services.AddValidatorsFromAssembly(assembly);

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("TransportationConnection")!
); ;

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("TransportationConnection")!);
    options.Schema.For<Driver>().Identity(x => x.Id);
}).UseLightweightSessions();

builder.Services.AddScoped<IDriverRepository, DriverRepository>();

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

var app = builder.Build();

app.UseCors(options =>
    options.AllowAnyHeader()
        .AllowAnyMethod()
        .WithOrigins(builder.Configuration["AllowedClients:AngularClient"]!, builder.Configuration["AllowedClients:AngularHttpsClient"]!)
   );

app.MapCarter();

app.UseExceptionHandler(options => { });

app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();
