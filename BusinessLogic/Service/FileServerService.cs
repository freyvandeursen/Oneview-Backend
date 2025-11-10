using BusinessLogic.Interface;
using DataAccess.Interface;

namespace Name
{
    internal class FileServerService : IFileServerService
    {
        private readonly IFileServerRepository _fileServerRepository;

        public FileServerService(IFileServerRepository fileServerRepository)
        {
            _fileServerRepository = fileServerRepository;
        }

        public async Task<List<string>> GetFilesByCustomerIdAsync(string customerId)
        {
            return await _fileServerRepository.GetFilesByCustomerIdAsync(customerId);
        }
    }
}