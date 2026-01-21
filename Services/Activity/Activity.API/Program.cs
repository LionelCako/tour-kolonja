
using Activity.API;
using Activity.API.Helpers;
using Activity.API.Services;
using Activity.Application;
using Activity.Infrastructure;
using Activity.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
        .AddApplicationServices()
        .AddInfrastructureServices(builder.Configuration)
        .AddApiServices();

builder.Services.AddCors();

builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

var app = builder.Build();

app.UseCors(options =>
    options.AllowAnyHeader()
        .AllowAnyMethod()
        .WithOrigins(builder.Configuration["AllowedClients:AngularClient"]!, builder.Configuration["AllowedClients:AngularHttpsClient"]!)
   );

app.UseApiServices();

if (app.Environment.IsDevelopment())
{
    await app.InitialiseDatabaseAsync();
}

app.Run();
