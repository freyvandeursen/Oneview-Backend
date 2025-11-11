using DataAccess.Interface;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DataAccess.Context;

namespace Test_Unit
{
    public static class TestDependencySetup
    {
        public static ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();

            //db
            services.AddDbContext<Database>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            //repos
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            
            services.AddScoped<IUserRepository, UserRepository>();

            return services.BuildServiceProvider();
        }
    }
}