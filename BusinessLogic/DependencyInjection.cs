using BusinessLogic.Interface;
using BusinessLogic.Service;
using Microsoft.Extensions.DependencyInjection;
using OneView_API.BLL;

namespace BusinessLogic
{

    public static class DependencyInjection
    {

        public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IHealthService, HealthService>();
            return services;
        }


    }

}
