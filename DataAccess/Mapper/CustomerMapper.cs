using DTO.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Mapper
{
    internal static class CustomerMapper
    {
        internal static DTOCustomer ToDTO(this Model.Customer customer) 
        {
            return new DTOCustomer
            {
                //Id = customer.Id,
                CustomerId = customer.CustomerId,
                Name = customer.Name,
                Address = customer.Address,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                DeactivationDate = customer.DeactivationDate
            };
        }

        internal static Model.Customer NewToModel(this DTOCustomer dtoCustomer) 
        {
            return new Model.Customer
            {
                Id = 0, // Id is set to 0 for new records; database will assign the actual Id
                CustomerId = dtoCustomer.CustomerId,
                Name = dtoCustomer.Name,
                Address = dtoCustomer.Address,
                Email = dtoCustomer.Email,
                PhoneNumber = dtoCustomer.PhoneNumber,
                VATNumber = dtoCustomer.VATNumber,
                DeactivationDate = dtoCustomer.DeactivationDate
            };
        }

        internal static Model.Customer UpdateToModel(this DTOCustomer dtoCustomer)
        {
            return new Model.Customer
            {
                //Id = dtoCustomer.Id,
                CustomerId = dtoCustomer.CustomerId,
                Name = dtoCustomer.Name,
                Address = dtoCustomer.Address,
                Email = dtoCustomer.Email,
                PhoneNumber = dtoCustomer.PhoneNumber,
                VATNumber = dtoCustomer.VATNumber,
                DeactivationDate = dtoCustomer.DeactivationDate
            };
        }
    }
}
