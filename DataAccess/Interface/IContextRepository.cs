
using DTO.Context;

namespace DataAccess.Interface {
    public interface IContextRepository {
        Task<List<ContextDto>> GetAllContextByCustomerIdAsync(string customerId);
    }
}