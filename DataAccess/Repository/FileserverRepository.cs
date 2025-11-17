using Amazon.S3;
using Amazon.S3.Model;
using DataAccess.Context;
using DataAccess.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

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

        public async Task SyncFileServerAndDatabaseByCustomerIdAsync(string customerId) {
            _logger.LogInformation("Syncing fileserver with database for customerId: {customerId}", customerId);

            var customer = await _db.Customers
                .Include(c => c.Contexts)
                    .ThenInclude(cx => cx.ContextData)
                        .ThenInclude(cd => cd.ContextDataType)
                .FirstOrDefaultAsync(c => c.CustomerId.ToUpper() == customerId.ToUpper())
                ?? throw new KeyNotFoundException($"Customer with ID {customerId} does not exist");

            var fileContextType = await _db.ContextType.FirstOrDefaultAsync(ct => ct.TypeName == "File")
                                  ?? throw new Exception("Could not find ContextType 'File'");

            var contextDataTypes = await _db.ContextDataType
                .Where(dt => dt.Name == "FileExtension" || dt.Name == "FileSize" || dt.Name == "LastModified")
                .ToListAsync();

            var fileExtensionType = contextDataTypes.First(dt => dt.Name == "FileExtension");
            var fileSizeType = contextDataTypes.First(dt => dt.Name == "FileSize");
            var lastModifiedType = contextDataTypes.First(dt => dt.Name == "LastModified");

            var s3Objects = await _client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _bucket });
            var customerFiles = s3Objects.S3Objects
                .Where(f => f.Key.Split("/").Length > 2 && f.Key.Split("/")[2].Equals(customerId))
                .ToList();

            var now = DateTime.UtcNow;

            foreach (var file in customerFiles) {
                var context = customer.Contexts.FirstOrDefault(c => c.ReferenceLink == file.Key);

                if (context == null) {
                    context = await _db.Context
                        .Include(c => c.ContextData)
                            .ThenInclude(cd => cd.ContextDataType)
                        .FirstOrDefaultAsync(c => c.ReferenceLink == file.Key && c.CustomerId == null);

                    if (context != null) {
                        context.CustomerId = customer.Id;
                        context.LastUpdated = now;
                        customer.Contexts.Add(context);
                    }
                }

                if (context == null) {
                    context = new Model.Context {
                        Name = Path.GetFileName(file.Key),
                        ReferenceLink = file.Key,
                        CreatedAt = now,
                        LastUpdated = now,
                        CustomerId = customer.Id,
                        ContextType = fileContextType,
                        ContextTypeId = fileContextType.Id,
                        ContextData = new List<Model.ContextData>()
                    };
                    customer.Contexts.Add(context);
                }
                else {
                    context.LastUpdated = now;
                }

                UpsertContextData(context, "FileExtension", Path.GetExtension(file.Key), fileExtensionType);
                UpsertContextData(context, "FileSize", file.Size.ToString() ?? "Unknown", fileSizeType);
                UpsertContextData(context, "LastModified", file.LastModified?.ToString() ?? "Unknown", lastModifiedType);
            }

            await _db.SaveChangesAsync();
        }

        private void UpsertContextData(Model.Context context, string key, string value, Model.ContextDataType type) {
            var existing = context.ContextData.FirstOrDefault(cd => cd.KeyName == key);
            if (existing != null) {
                existing.Value = value;
                existing.ContextDataType = type;
                existing.ContextDataTypeId = type.Id;
            }
            else {
                context.ContextData.Add(new Model.ContextData {
                    KeyName = key,
                    Value = value,
                    Context = context,
                    ContextId = context.Id,
                    ContextDataType = type,
                    ContextDataTypeId = type.Id
                });
            }
        }


    }
}