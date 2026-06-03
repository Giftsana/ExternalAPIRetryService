using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using ExternalAPIRetryService.DTO;
using ExternalAPIRetryService.Service;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExternalAPIRetryService.Tests
{
    public class CustomerServiceTests
    {
        [Fact]
        public async Task GetCustomerAsync_ShouldReturnCustomer_WhenExternalApiReturnsSuccess()
        {
            // Arrange
            var handler = new MockHttpMessageHandler(HttpStatusCode.OK, """
        {
            "id": 1,
            "name": "Leanne Graham",
            "address": {
                "street": "Kulas Light",
                "city": "Gwenborough"
            }
        }
        """);

            var httpClient = new HttpClient(handler);

            var service = new CustomerService(
                httpClient,
                NullLogger<CustomerService>.Instance);

            // Act
            var result = await service.GetCustomerAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.CustomerId.Should().Be(1);
            result.Name.Should().Be("Leanne Graham");
            result.Address.Should().Be("Kulas Light,Gwenborough");
        }
    }
}
