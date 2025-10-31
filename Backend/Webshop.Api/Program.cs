using Webshop.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Webshop API", Version = "v1" });
});

// Add MVC controllers
builder.Services.AddControllers();

// Infrastructure + EF Core (SQL Server)
// For testing, skip DbContext registration (will be added in test factory)
if (builder.Environment.EnvironmentName != "Testing")
{
    builder.Services.AddInfrastructure(builder.Configuration);
}
else
{
    // Register services only (DbContext will be registered by test factory)
    builder.Services.AddScoped<Webshop.Core.Abstractions.IProductService, Webshop.Infrastructure.Services.ProductService>();
    builder.Services.AddScoped<Webshop.Core.Abstractions.IOrderService, Webshop.Infrastructure.Services.OrderService>();
    builder.Services.AddScoped<Webshop.Core.Abstractions.IPaymentService, Webshop.Infrastructure.Services.FakePaymentService>();
    builder.Services.AddScoped<Webshop.Core.Abstractions.IEmailService, Webshop.Infrastructure.Services.FakeEmailService>();
    builder.Services.AddScoped<Webshop.Core.Abstractions.IDiscountService, Webshop.Infrastructure.Services.DiscountService>();
    builder.Services.AddScoped<Webshop.Core.Abstractions.IPricingService, Webshop.Infrastructure.Services.PricingService>();
}

// CORS
var frontendBaseUrl = builder.Configuration["Frontend:BaseUrl"]
    ?? builder.Configuration["Frontend__BaseUrl"];
const string CorsPolicyName = "FrontendPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        if (!string.IsNullOrWhiteSpace(frontendBaseUrl))
        {
            policy.WithOrigins(frontendBaseUrl)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Webshop API v1"));

app.UseCors(CorsPolicyName);

// Map attribute routed controllers (e.g., api/[controller])
app.MapControllers();

// Migrate and seed
await DbInitializer.InitializeAsync(app.Services);

app.MapGet("/", () => Results.Ok(new { name = "Webshop API", version = "v1" }));

app.Run();

// Make the implicit Program class public for integration tests
public partial class Program { }
