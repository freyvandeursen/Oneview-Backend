namespace BusinessLogic.Interface {
    public interface IFileServerService {
        Task SyncFileServerAndDatabaseByCustomerIdAsync(string cusomterId);
        Task<string> GeneratePreSignedUrlAsync(string fileKey);
    }

}