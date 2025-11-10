namespace BusinessLogic.Interface
{
    public interface IFileServerService
    {
        Task<List<string>> GetFilesByCustomerIdAsync(string cusomterId);
    }

}