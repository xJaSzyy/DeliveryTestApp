using backend.Contexts;
using Microsoft.EntityFrameworkCore;

namespace backend;

public static class DependencyInjection
{
    public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                o =>
                {
                    o.UseNetTopologySuite();
                })
                .UseSnakeCaseNamingConvention());
    }
}