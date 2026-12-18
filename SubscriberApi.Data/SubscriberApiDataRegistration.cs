using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SubscriberApi.Data
{
    public static class SubscriberApiDataRegistration
    {
        public static IServiceCollection AddSubscriberApiData(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SubscriberApiDbContext>(opt =>
                opt.UseNpgsql(configuration.GetConnectionString("SubApiDbConnection")));
            return services;
        }
    }
}
