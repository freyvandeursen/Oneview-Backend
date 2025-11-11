using System;
using System.ComponentModel.DataAnnotations;
using BusinessLogic.Interface;
using DTO.Customer;
using Reqnroll;
using Xunit;
using FluentAssertions;

namespace Test_BDD.StepDefinitions
{
    [Binding]
    public class CustomerServiceStepDefinitions
    {
        private readonly ICustomerService _customerService;
      
        private DTOCustomer? newCustomer;

        public CustomerServiceStepDefinitions(ICustomerService customerService)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        }


        [Given("I create a new customer with ID {string}")]
        public void GivenICreateANewCustomerWithID(string customerId)
        {
            newCustomer = new DTOCustomer
            {
                CustomerId = customerId,
                Name = "Johnny Doey",
                Address = "Electric ave."
            };
        }

        [When("I add the customer")]
        public void WhenIAddTheCustomer()
        {
            _customerService.AddCustomer(newCustomer!);
        }

        [Then("the customer should be retrievable by ID {string}")]
        public void ThenTheCustomerShouldBeRetrievableByID(string customerId)
        {
            var retrievedCustomer = _customerService.GetCustomerById(customerId);
            retrievedCustomer.Should().BeEquivalentTo(newCustomer);
        }
    }
}
