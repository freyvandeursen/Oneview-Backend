using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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

            //logger
            services.AddLogging();

            //repos
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILabelRepository, LabelRepository>();

            services.AddScoped<IContactRepository, ContactRepository>();

            return services.BuildServiceProvider();
        }
    }
}