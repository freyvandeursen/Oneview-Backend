using DataAccess;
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

            //Database connection
            services.AddDbContext<Database>(options =>
                options.UseSqlServer("Server = localhost; Database = OneViewTest; User Id = OneViewApp; Password = LiC8ri7NVyQj8kifxuwJ; Encrypt = True; TrustServerCertificate = True; "));

            //Create logging
            services.AddLogging();

            //DataAccess services
            services.AddLogging();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IHealthRepository, HealthRepository>();
            services.AddScoped<IFileServerRepository, FileServerRepository>();
            services.AddScoped<IContextRepository, ContextRepository>();
            services.AddScoped<ILabelRepository, LabelRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();

            //Build service provider
            var provider = services.BuildServiceProvider();

            //Deploy database updates
            DependencyInjection.ApplyDatabaseUpdates(provider);

            return provider;
        }
    }
}