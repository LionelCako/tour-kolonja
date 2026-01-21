using BuildingBlocks.Exceptions.Handler;
using Content.API.Helpers;
using Content.API.Models;
using Content.API.Services;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

var assembly = typeof(Program).Assembly;

builder.Services.AddCors();

//setup
builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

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

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("ContentDatabase")!);
    options.Schema.For<ContentMain>().Identity(x => x.Id);
}).UseLightweightSessions();

//cross cutting concerns

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("ContentDatabase")!); ;

var app = builder.Build();

//http pipeline configurations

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
