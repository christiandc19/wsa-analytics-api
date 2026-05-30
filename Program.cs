using Microsoft.EntityFrameworkCore;
using wsa_analytics_api.Data;
using wsa_analytics_api.Services;


var builder = WebApplication.CreateBuilder(args);

// ==========================================
// Database Connection
// Registers AnalyticsDbContext with SQL Server
// ==========================================
builder.Services.AddDbContext<AnalyticsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// Controller Support
// Allows files inside the Controllers folder to work
// Example: AnalyticsController.cs
// ==========================================
builder.Services.AddControllers();

// ==========================================
// Service Registration
// Allows controllers to use AnalyticsService
// ==========================================
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

// Swagger/OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger only during development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==========================================
// Maps controller endpoints
// Example: /api/Analytics/track
// ==========================================
app.MapControllers();

app.Run();