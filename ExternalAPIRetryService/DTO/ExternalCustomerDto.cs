using System.ComponentModel.DataAnnotations;
namespace ExternalAPIRetryService.DTO
{
    public class ExternalCustomerDto
    {
        public int Id { get; set; }        
        public string Name { get; set; } = string.Empty;                      
        public ExternalAddressDto Address { get; set; } = new();
    }
}
