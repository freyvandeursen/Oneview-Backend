using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Interface;
using DTO.Customer;
using DataAccess.Repository;

namespace BusinessLogic.Service
{
    public static class CustomerService
    {
        public static DTOCustomer? GetCustomerById(string CustomerId)
        {
            IIdbCustomer db = new CustomerRepo();
            return db.GetCustomerById(CustomerId);
        }

        public static List<DTOCustomer> GetCustomers()
        {
            IIdbCustomer db = new CustomerRepo();
            return db.GetCustomers();
        }

        public static void AddCustomer(DTOCustomer dtoCustomer)
        {
            IIdbCustomer db = new CustomerRepo();
            db.AddCustomer(dtoCustomer);
        }
    }
}
