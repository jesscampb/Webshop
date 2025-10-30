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
builder.Services.AddInfrastructure(builder.Configuration);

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
