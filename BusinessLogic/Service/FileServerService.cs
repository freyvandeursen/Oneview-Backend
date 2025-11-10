using BusinessLogic.Interface;
using DataAccess.Interface;
using DataAccess.Model;

namespace BusinessLogic.Service {
    internal class FileServerService : IFileServerService {
        private readonly IFileServerRepository _fileServerRepository;

        public FileServerService(IFileServerRepository fileServerRepository) {
            _fileServerRepository = fileServerRepository;
        }

        public async Task<string> GeneratePreSignedUrlAsync(string fileKey) {
            return await _fileServerRepository.GeneratePreSignedUrlAsync(fileKey);
        }

        public async Task<List<Metadata>> GetFilesByCustomerIdAsync(string customerId) {
            return await _fileServerRepository.GetFilesByCustomerIdAsync(customerId);
        }
    }
}