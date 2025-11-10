using DataAccess.Model;

namespace DataAccess.Interface {

    public interface IFileServerRepository {
        Task<List<Metadata>> GetFilesByCustomerIdAsync(string customerId);

        Task<string> GeneratePreSignedUrlAsync(string fileKey);

    }
}