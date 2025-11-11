using DTO.Context;

namespace BusinessLogic.Interface {

    public interface IContextService {
        List<DTOContext>? GetAllContextByCustomerId(string CustomerId);
    }
}