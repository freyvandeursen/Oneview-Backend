using DataAccess.Interface;
using DTO.Customer;
using Microsoft.Extensions.DependencyInjection;
using FluentAssertions;

namespace Test_Unit
{
    [TestFixture]
    public class DAL_CustomerRepository
    {
        private ICustomerRepository customerRepository;

        [SetUp]
        public void SetUp()
        {
            var serviceProvider = TestDependencySetup.BuildServiceProvider();
            customerRepository = serviceProvider.GetRequiredService<ICustomerRepository>();
        }

        [Test]
        public void AddCustomer_ShouldAddCustomerRetrievableByID()
        {

            //Arrange
            var customer = new DTOCustomer
            {
                CustomerId = "CUST777",
                Name = "Janey doe",
                Address = "Summin st."
            };

            //Act
            customerRepository.AddCustomer(customer);
            var retrievedCustomer = customerRepository.GetCustomerById("CUST777");

            //Assert       
            retrievedCustomer.Should().NotBeNull();
            retrievedCustomer.CustomerId.Should().Be("CUST777");
            retrievedCustomer.Name.Should().Be("Janey doe");
            retrievedCustomer.Address.Should().Be("Summin st.");
        }
    }
}
