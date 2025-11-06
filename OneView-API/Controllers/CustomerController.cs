using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLogic.Service;
using DTO.Customer;

namespace OneView_API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        [HttpGet("{CustomerId}")]
        //[Authorize] // <-- Brugeren skal være authenticated (rolle er underordnet)
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCustomerById(string CustomerId)
        {
            try
            {
                var customer = CustomerService.GetCustomerById(CustomerId);
                if (customer == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Customer Not Found",
                        Detail = $"No customer found with ID {CustomerId}.",
                        Status = StatusCodes.Status404NotFound
                    });
                }
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCustomers()
        {
            try
            {
                var customers = CustomerService.GetCustomers();
                if (customers == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "No Customers Found",
                        Detail = "There are no customers in the database.",
                        Status = StatusCodes.Status404NotFound
                    });
                }
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")] // <-- Brugeren skal være authenticated som ADMIN
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddCustomer([FromBody] DTOCustomer dtoCustomer)
        {
            try
            {

                if (dtoCustomer == null)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid Customer Data",
                        Detail = "The customer data provided is null.",
                        Status = StatusCodes.Status400BadRequest
                    });
                }
                CustomerService.AddCustomer(dtoCustomer);
                return CreatedAtAction(nameof(GetCustomerById), new { CustomerId = dtoCustomer.CustomerId }, dtoCustomer);
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Customer Already Exists",
                    Detail = argEx.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("{CustomerId}/{DeactivationDate:datetime}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeactivateCustomer(string CustomerId, DateTime DeactivationDate)
        {
            try
            {
                CustomerService.DeactivateCustomer(CustomerId, DeactivationDate);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{CustomerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ActivateCustomer(string CustomerId)
        {
            try
            {
                CustomerService.DeactivateCustomer(CustomerId, null);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"Internal server error: {ex.Message}");
            }
        }

    }
}
