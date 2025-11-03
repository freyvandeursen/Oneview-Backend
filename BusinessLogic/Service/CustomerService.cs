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
        public static DTOCustomer? GetCustomerById(int id)
        {
            IIdbCustomer db = new CustomerRepo();
            return db.GetCustomerById(id);
        }

        public static void AddCustomer(DTOCustomer dtoCustomer)
        {
            IIdbCustomer db = new CustomerRepo();
            db.AddCustomer(dtoCustomer);
        }
    }
}
