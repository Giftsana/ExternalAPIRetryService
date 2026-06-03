using ExternalAPIRetryService.Models;
namespace ExternalAPIRetryService.Service
{
    public interface ICustomerService
    {
         Task<Customer?> GetCustomerAsync(int customerid);
    }
}
