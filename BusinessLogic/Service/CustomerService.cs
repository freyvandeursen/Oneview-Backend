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

        public static List<DTOCustomer>? GetCustomers()
        {
            IIdbCustomer db = new CustomerRepo();
            return db.GetCustomers();
        }

        public static void AddCustomer(DTOCustomer dtoCustomer)
        {
            IIdbCustomer db = new CustomerRepo();
            db.AddCustomer(dtoCustomer);
        }
        public static void DeactivateCustomer(string CustomerId, DateTime? DeactivationDate)
        {
            IIdbCustomer db = new CustomerRepo();
            DTOCustomer? customer = db.GetCustomerById(CustomerId);
            if (customer == null)
            {
                throw new Exception($"Customer with ID {CustomerId} not found.");
            }
            customer.DeactivationDate = DeactivationDate;
            if (!db.UpdateCustomer(customer)) 
            {
                throw new Exception($"Failed to deactivate customer with ID {CustomerId}.");
            }
            
        }
    }
}
