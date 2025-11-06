using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    internal class Customer
    {
        public required int Id { get; set; }
        public required string CustomerId { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? VATNumber { get; set; }
        public DateTime? DeactivationDate { get; set; }
    }
}
