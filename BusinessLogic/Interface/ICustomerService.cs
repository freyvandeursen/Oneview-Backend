using DTO.Customer;

namespace BusinessLogic.Interface
{

    public interface ICustomerService
    {
        public DTOCustomer? GetCustomerById(string CustomerId);
        public List<DTOCustomer>? GetCustomers();
        public void AddCustomer(DTOCustomer dtoCustomer);
        public void DeactivateCustomer(string CustomerId, DateTime? DeactivationDate);
    }
}
