using Microsoft.EntityFrameworkCore;
using Serilog;
using SubscriberApi.Core.Services;
using SubscriberApi.Data;
using SubscriberApi.Web.Components.ExceptionHandling;
using SubscriberApi.Web.Components.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSubscriberApiData(builder.Configuration);

builder.Services.AddSingleton<ISubscriberService, SubscriberService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

await using var scope = app.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<SubscriberApiDbContext>();

try
{
    await db.Database.OpenConnectionAsync();
    app.Logger.LogInformation("Connected");

    await db.Database.CloseConnectionAsync();
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Connection failed");
}

app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler();
}

app.MapControllers();

app.Run();
