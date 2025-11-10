using System.Threading.Tasks;
using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.S3;
using Amazon.S3.Model;
using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneView_API.DLA;

namespace DataAccess
{

    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {

            // AWS Configuration
            var awsOptions = configuration.GetAWSOptions();
            awsOptions.Region = RegionEndpoint.EUNorth1;

            services.AddDefaultAWSOptions(awsOptions);
            services.AddAWSService<IAmazonS3>();

            // Database context
            services.AddDbContext<Database>();

            // Respositories
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IHealthRepository, HealthRepository>();
            services.AddScoped<IFileServerRepository, FileServerRepository>();

            return services;
        }

        public static void ApplyDatabaseUpdates(IServiceProvider servies)
        {

            using (var scope = servies.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;

                try
                {
                    var dbContext = serviceProvider.GetRequiredService<Database>();
                    var path = Path.Combine(AppContext.BaseDirectory, "Context", "change.sql");
                    ChangeSqlExecutor.ApplyPendingChanges(dbContext, path);
                    Console.WriteLine("Database updates applied successfully.");
                }
                catch (Exception)
                {
                    Console.WriteLine("An error occurred while applying database updates.");
                    throw;
                }
            }

        }

    }

}
