using Reqnroll.Microsoft.Extensions.DependencyInjection;
using BusinessLogic.Interface;
using DataAccess.Repository;
using DataAccess.Interface;
using BusinessLogic.Service;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Test_BDD
{
    [Binding]
    public class DependencySetup
    {
        [ScenarioDependencies]
        public static IServiceCollection createServices()
        {
            var services = new ServiceCollection();

            //db
            services.AddDbContext<Database>(options => 
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            //services/repos
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerService, CustomerService>();

            return services;
        }
    }
}
