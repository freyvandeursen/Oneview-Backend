using BusinessLogic.Interface;
using BusinessLogic.Service;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic {

    public static class DependencyInjection {

        public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services) {
            services.AddScoped<IFileServerService, FileServerService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IHealthService, HealthService>();
            services.AddScoped<IContextService, ContextService>();
            services.AddScoped<ILabelService, LabelService>();
            services.AddScoped<IContactService, ContactService>();

            services.AddHostedService<ContextSyncJob>();
            return services;
        }


    }

}