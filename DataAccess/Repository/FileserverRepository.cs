using Amazon.S3;
using DataAccess.Interface;
using Microsoft.Extensions.Configuration;

namespace DataAccess.Repository
{

    internal class FileServerRepository : IFileServerRepository
    {

        private readonly IAmazonS3 _client;
        private readonly string _bucket = String.Empty;

        public FileServerRepository(IAmazonS3 client, IConfiguration configuration)
        {
            _client = client;
            _bucket = configuration["AWS:BucketName"]!;
        }



        public async Task<List<string>> GetFilesByCustomerIdAsync(string customerId)
        {
            var data = await _client.ListObjectsV2Async(new Amazon.S3.Model.ListObjectsV2Request
            {
                BucketName = _bucket
            });

            return data.S3Objects.
                Select(file => file.Key)
                .Where(key => key.Contains(customerId))
                .ToList();
        }
    }
}
