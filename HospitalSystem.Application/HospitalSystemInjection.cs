using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalSystem.Application
{
    public static class HospitalSystemInjection
    {
        public static IServiceCollection AddHospitalApplication(this IServiceCollection services, IConfiguration config)
        {

            services.AddDbContext<HospitalDbContext>(opt =>
            {
                opt.UseSqlServer(config.GetConnectionString("DbConnection"));
            });

            return services;
        }
    }
}
