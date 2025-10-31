using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.Abstractions;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, FakePaymentService>();
        services.AddScoped<IEmailService, FakeEmailService>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<IPricingService, PricingService>();

        return services;
    }
}


