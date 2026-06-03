using ExternalAPIRetryService.Service;
using Microsoft.AspNetCore.Mvc;
using ExternalAPIRetryService.Models;

namespace ExternalAPIRetryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;        
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _customerService.GetCustomerAsync(id);
                        
            if (customer == null)
                return NotFound($"Customer with id {id} was not found");
            return Ok(customer);
        }
    }
}
