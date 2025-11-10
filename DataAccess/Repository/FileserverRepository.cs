using Amazon.S3;
using Amazon.S3.Model;
using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace DataAccess.Repository {

    internal class FileServerRepository : IFileServerRepository {

        private readonly IAmazonS3 _client;
        private readonly string _bucket = string.Empty;
        private readonly Database _db;
        private readonly IConnectionMultiplexer _connectionMultiplexer;

        public FileServerRepository(IAmazonS3 client, IConfiguration configuration, Database db, IConnectionMultiplexer connectionMultiplexer) {
            _client = client;
            _bucket = configuration["AWS:BucketName"]!;
            _db = db;
            _connectionMultiplexer = connectionMultiplexer;
        }

        public async Task<string> GeneratePreSignedUrlAsync(string fileKey) {

            // TODO: Check DB for presignedUrl
            var redis = _connectionMultiplexer.GetDatabase();
            var cacheKey = $"presigned:{fileKey}";

            var cacheUrl = await redis.StringGetAsync(cacheKey);
            if (!cacheUrl.IsNullOrEmpty) {
                Console.WriteLine("Found in redis");
                return cacheUrl.ToString();
            }

            var request = new GetPreSignedUrlRequest {
                BucketName = _bucket,
                Key = fileKey,
                Expires = DateTime.UtcNow.AddMinutes(15),
                Verb = HttpVerb.GET
            };

            var url = await _client.GetPreSignedURLAsync(request);

            Console.WriteLine("Saving to redis");
            await redis.StringSetAsync(cacheKey, url, TimeSpan.FromMinutes(14));

            return url;
        }

        public async Task<List<Metadata>> GetFilesByCustomerIdAsync(string customerId) {

            var exist = await _db.Customers.AnyAsync(c => c.CustomerId.Equals(customerId));

            if (!exist) {
                throw new KeyNotFoundException($"Customer with ID {customerId} does not exist");
            }

            // TODO: Check DB for metadata

            var data = await _client.ListObjectsV2Async(new ListObjectsV2Request {
                BucketName = _bucket
            });

            return data.S3Objects
                .Where(file => {
                    var parts = file.Key.Split("/");
                    return parts.Length > 2 && parts[2].Equals(customerId);
                })
                .Select(file => new Metadata {
                    FileKey = file.Key,
                    LastModified = file.LastModified,
                    Size = file.Size,
                    CustomerId = customerId
                })
                .OrderByDescending(file => file.LastModified)
                .ToList();
        }
    }
}