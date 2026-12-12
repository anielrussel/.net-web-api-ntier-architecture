using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NTierArchitecture.Infrastructure.DataContext;
using NTierArchitecture.Infrastructure.Interfaces;
using NTierArchitecture.Infrastructure.Repositories;

namespace NTierArchitecture.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            //Register database
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));


            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            return services;
        }
    }
}
