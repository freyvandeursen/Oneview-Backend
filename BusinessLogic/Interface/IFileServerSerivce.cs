using DataAccess.Model;

namespace BusinessLogic.Interface {
    public interface IFileServerService {
        Task<List<Metadata>> GetFilesByCustomerIdAsync(string cusomterId);

        Task<string> GeneratePreSignedUrlAsync(string fileKey);
    }

}