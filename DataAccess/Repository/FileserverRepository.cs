using Amazon.S3;
using Amazon.S3.Model;
using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace DataAccess.Repository {

    internal class FileServerRepository : IFileServerRepository {

        private readonly IAmazonS3 _client;
        private readonly string _bucket = string.Empty;
        private readonly Database _db;
        private readonly IConnectionMultiplexer _connectionMultiplexer;
        private readonly ILogger<FileServerRepository> _logger;

        public FileServerRepository(IAmazonS3 client,
                                    IConfiguration configuration,
                                    Database db,
                                    IConnectionMultiplexer connectionMultiplexer,
                                    ILogger<FileServerRepository> logger) {
            _client = client;
            _bucket = configuration["AWS:BucketName"]!;
            _db = db;
            _connectionMultiplexer = connectionMultiplexer;
            _logger = logger;
        }

        public async Task<string> GeneratePreSignedUrlAsync(string fileKey) {

            _logger.LogInformation("Generating pre-signed URL for file {fileKey}", fileKey);

            var redis = _connectionMultiplexer.GetDatabase();
            var cacheKey = $"presigned:{fileKey}";

            var cacheUrl = await redis.StringGetAsync(cacheKey);
            if (!cacheUrl.IsNullOrEmpty) {
                _logger.LogInformation("Cache hit for file {fileKey}", fileKey);
                return cacheUrl.ToString();
            }

            try {
                var request = new GetPreSignedUrlRequest {
                    BucketName = _bucket,
                    Key = fileKey,
                    Expires = DateTime.UtcNow.AddMinutes(15),
                    Verb = HttpVerb.GET
                };

                var url = await _client.GetPreSignedURLAsync(request);

                await redis.StringSetAsync(cacheKey, url, TimeSpan.FromMinutes(14));
                _logger.LogInformation("Cached pre-signed URL for file {fileKey}", fileKey);

                return url;
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Failed to generate pre-signed URL for file {fileKey}", fileKey);
                throw;
            }
        }

        public async Task<List<Metadata>> GetFilesByCustomerIdAsync(string customerId) {

            _logger.LogInformation("Retrieving metadata files for customerId: {customerId}", customerId);

            var redis = _connectionMultiplexer.GetDatabase();
            var cacheKey = $"metadata:{customerId}";
            var cacheData = await redis.StringGetAsync(cacheKey);

            if (!cacheData.IsNullOrEmpty) {
                try {
                    var files = JsonSerializer.Deserialize<List<Metadata>>(cacheData.ToString())!;
                    _logger.LogInformation("Cache hit for metadata with customerId: {customerId}", customerId);
                    return files;
                }
                catch (Exception) {
                    _logger.LogWarning("Failed to deserilize cached metadata for customerId: {customerId}, cachekey: {cacheKey}",
                                       customerId,
                                       cacheKey);
                }
            }

            // Should we check if customer is deactivated
            var exist = await _db.Customers.AnyAsync(c => c.CustomerId.Equals(customerId));

            if (!exist) {
                throw new KeyNotFoundException($"Customer with ID {customerId} does not exist");
            }

            try {

                var data = await _client.ListObjectsV2Async(new ListObjectsV2Request {
                    BucketName = _bucket
                });


                var files = data.S3Objects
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


                await redis.StringSetAsync(cacheKey, JsonSerializer.Serialize(files), TimeSpan.FromMinutes(10));
                _logger.LogInformation("Cached metadata files for customerId: {customerId}", customerId);

                return files;
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Failed to retrieve metadata for customerId: {customerId}", customerId);
                throw;
            }
        }
    }
}