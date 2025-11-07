using Amazon.Runtime;
using Amazon.S3;
using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneView_API.DLA;

namespace DataAccess
{

    public static class DepenencyInjection
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services)
        {

            services.AddDbContext<Database>((serviceProvider, options) =>
            {
                var connection = serviceProvider.GetRequiredService<IConfiguration>();
                options.UseSqlServer(connection.GetConnectionString("DefaultConnection"));
                options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
            });

            services.AddSingleton<IAmazonS3>(s =>
            {
                return new AmazonS3Client(
            "",
            "",
            ""
          );
            });

            services.AddScoped<IS3Repository, S3Repository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IHealthRepository, HealthRepository>();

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
