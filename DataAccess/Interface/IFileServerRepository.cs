namespace DataAccess.Interface
{

    public interface IFileServerRepository
    {
        Task<List<string>> GetFilesByCustomerIdAsync(string customerId);
    }

}