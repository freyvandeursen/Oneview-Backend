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
using StackExchange.Redis;
using System.Threading.Tasks;

namespace DataAccess {

    public static class DependencyInjection {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services) {
            // Database context
            services.AddDbContext<Database>();

            // Respositories
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IHealthRepository, HealthRepository>();
            services.AddScoped<IFileServerRepository, FileServerRepository>();

            return services;
        }

        public static IServiceCollection SetupRedis(this IServiceCollection services, IConfiguration configuration) {
            var connectionString = configuration["REDIS:ConnectionString"]!;
            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(connectionString));
            return services;
        }

        public static IServiceCollection SetupAWS(this IServiceCollection services, IConfiguration configuration) {
            var accessKey = configuration["AWS:AccessKey"];
            var secretKey = configuration["AWS:SecretKey"];
            var serviceUrl = configuration["AWS:ServiceURL"];

            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            var config = new AmazonS3Config {
                ServiceURL = serviceUrl,
            };

            var s3Client = new AmazonS3Client(credentials, config);

            services.AddSingleton<IAmazonS3>(s3Client);

            return services;
        }

        public static void ApplyDatabaseUpdates(IServiceProvider servies) {

            using var scope = servies.CreateScope();
            var serviceProvider = scope.ServiceProvider;

            try {
                var dbContext = serviceProvider.GetRequiredService<Database>();
                var path = Path.Combine(AppContext.BaseDirectory, "Context", "change.sql");
                ChangeSqlExecutor.ApplyPendingChanges(dbContext, path);
                Console.WriteLine("Database updates applied successfully.");
            }
            catch (Exception) {
                Console.WriteLine("An error occurred while applying database updates.");
                throw;
            }

        }

    }

}