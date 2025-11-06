using DTO.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interface
{
    public interface ICustomerRepository
    {
        // Define method signatures for customer-related database operations
        void AddCustomer(DTOCustomer dtoCustomer);
        List<DTOCustomer>? GetCustomers();
        DTOCustomer? GetCustomerById(string CustomerId);
        bool UpdateCustomer(DTOCustomer dtoCustomer);
    }
}
