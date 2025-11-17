
namespace DataAccess.Interface {

    public interface IFileServerRepository {

        Task SyncFileServerAndDatabaseByCustomerIdAsync(string customerId);

        Task<string> GeneratePreSignedUrlAsync(string fileKey);

    }
}
