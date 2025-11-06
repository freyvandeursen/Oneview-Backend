using BusinessLogic.Interface;
using BusinessLogic.Service;
using DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic
{

    public static class DependencyInjection
    {

        public static IServiceCollection AddBusinessLogicServies(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            return services;
        }


    }

}
