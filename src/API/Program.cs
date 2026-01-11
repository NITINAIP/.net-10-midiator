using top.carservices.API.Middleware;
using top.carservices.Application;
using top.carservices.Infrastructure;
using Serilog;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Serilog configuration
builder.Host.UseSerilog((ctx, lc) =>
{
    var serilogConfig = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("serilog.json", optional: false, reloadOnChange: true)
        .Build();

    lc.ReadFrom.Configuration(serilogConfig);
});

// Add Swagger and Scalar
builder.Services.AddOpenApi();

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandler>();
app.MapControllers();
// Configure pipeline (Development only)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle($"{builder.Environment.ApplicationName} API")
            .WithTheme(ScalarTheme.Purple)  // สีม่วงสวยๆ
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}
app.Run();

namespace top.carservices.API
{
    public partial class Program { }

}
