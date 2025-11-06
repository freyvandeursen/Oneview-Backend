using Amazon.S3;
using DataAccess.Interface;

namespace DataAccess.Repository
{

    public class S3Repository : IS3Repository
    {

        private readonly AmazonS3Client _client;

        public S3Repository()
        {
            _client = new AmazonS3Client();
        }

        public Task<List<string>> ListObjectsAsync()
        {
            throw new NotImplementedException();
        }
    }

}
