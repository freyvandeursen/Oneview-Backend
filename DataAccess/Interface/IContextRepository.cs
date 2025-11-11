using DTO.Context;

namespace DataAccess.Interface
{
    public interface IContextRepository
    {
        List<DTOContext>? GetAllContextByCustomerId(string customerId);
    }
}