using ExternalAPIRetryService.DTO;
using ExternalAPIRetryService.Models;
using ExternalAPIRetryService.Service;
using Microsoft.Extensions.Logging;

namespace ExternalAPIRetryService.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CustomerService> _logger;
        public CustomerService(HttpClient httpClient, ILogger<CustomerService> logger)
        {
            _httpClient = httpClient;    
            _logger = logger;
            
        }
        public async Task<Customer?> GetCustomerAsync(int customerid)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://jsonplaceholder.typicode.com/users/{customerid}");
                
                response.EnsureSuccessStatusCode();

                var customerDto = await response.Content.ReadFromJsonAsync<ExternalCustomerDto>();

                if (customerDto == null)
                    return null;

                return new Customer
                {
                    CustomerId = customerDto.Id,
                    Name = customerDto.Name,
                    Address = $"{customerDto.Address.Street},{customerDto.Address.City}"
                };
            }
            catch (HttpRequestException ex)
            {
                //400, 404 flow here instantly w/o retrying
                _logger.LogError(ex, "Failed to fetch customer {CustomerId}. Status Code: {StatusCode}", customerid, ex.StatusCode);
                throw;
            }
        }
    }
}
