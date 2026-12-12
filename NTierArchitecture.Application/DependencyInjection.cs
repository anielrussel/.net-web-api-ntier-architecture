using Microsoft.Extensions.DependencyInjection;
using NTierArchitecture.Application.Interfaces;
using NTierArchitecture.Application.Services;

namespace NTierArchitecture.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();

            return services;
        }
    }
}
