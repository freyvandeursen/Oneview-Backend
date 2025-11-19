using DTO.Context;

namespace BusinessLogic.Interface
{
    public interface IContextService
    {
        Task<List<ContextDto>> GetAllContextByCustomerIdAsync(string CustomerId);
    }
}
