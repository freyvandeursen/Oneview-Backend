using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;
using DTO.Customer;
using DataAccess.Mapper;
using DataAccess.Interface;
using System.Data.Common;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;

namespace DataAccess.Repository
{
    public class CustomerRepo : IIdbCustomer
    {

        public CustomerRepo()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Context", "change.sql");
            using (var db = new Context.DBData())
                Context.ChangeSqlExecutor.ApplyPendingChanges(db, path);
        }
        public void AddCustomer(DTOCustomer dtoCustomer)
        {
            using (var db = new Context.DBData())
            {
                try
                {
                    Customer customer = dtoCustomer.NewToModel();
                    db.Add(customer);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding customer: {ex.Message}");
                    throw new Exception("Failed to add customer", ex);
                }
            }
        }
        public DTOCustomer? GetCustomerById(string CustomerId)

        {
            using (var db = new Context.DBData())
            {
                try
                {
                    Customer? customer = (from c in db.Set<Customer>()
                                                   where c.CustomerId == CustomerId
                                                   select c).FirstOrDefault();

                    // Not found should be handled by the caller.
                    if (customer == null) return null;

                    return CustomerMapper.ToDTO(customer);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving customer by ID: {ex.Message}");
                    throw new Exception("Failed to retrieve customer", ex);
                }
            }
        }

        public List<DTOCustomer>? GetCustomers()
        {
            using (var db = new Context.DBData())
            {
                try
                {
                    var customers = (
                        from c in db.Customers
                        select c).ToList();

                    // Not found should be handled by the caller.
                    if (customers == null || customers.Count == 0) return null;
                    return CustomerMapper.ToDTO(customers);
                }
                catch (DbException ex)
                {
                    Console.WriteLine($"Database error retrieving customers: {ex.Message}");
                    throw new Exception("Failed to retrieve customers due to a database error.", ex);
                }
            }
        }
        public bool UpdateCustomer(DTOCustomer dtoCustomer)
        {
            using (var db = new Context.DBData())
            {
                try
                {
                    Customer? customer = (from c in db.Set<Customer>()
                                         where c.CustomerId == dtoCustomer.CustomerId
                                         select c).FirstOrDefault();

                    // Not found should be handled by the caller.
                    if (customer == null) return false;

                    customer = CustomerMapper.DTOToModel(dtoCustomer, customer);
                    db.Update(customer);
                    db.SaveChanges();
                    return true;

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating customer: {ex.Message}");
                    throw new Exception("Failed to update customer", ex);
                }
            }
        }
    }
}
