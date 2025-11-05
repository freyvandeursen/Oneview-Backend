using DTO.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interface
{
    public interface IIdbCustomer
    {
        // Define method signatures for customer-related database operations
        void AddCustomer(DTO.Customer.DTOCustomer dtoCustomer);
        List<DTO.Customer.DTOCustomer> GetCustomers();
        DTO.Customer.DTOCustomer? GetCustomerById(string CustomerId);
        bool UpdateCustomer(DTOCustomer dtoCustomer);
    }
}
