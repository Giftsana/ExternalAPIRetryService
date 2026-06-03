using ExternalAPIRetryService.Service;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ExternalAPIRetryService.Tests
{
    public class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _responseContent;

        public MockHttpMessageHandler(HttpStatusCode statusCode, string responseContent)
        {
            _statusCode = statusCode;
            _responseContent = responseContent;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_responseContent)
            };

            return Task.FromResult(response);
        }
        //404 Test
        [Fact]
        public async Task GetCustomerAsync_ShouldThrowHttpRequestException_WhenCustomerNotFound()
        {
            // Arrange
            var handler = new MockHttpMessageHandler(HttpStatusCode.NotFound, "");

            var httpClient = new HttpClient(handler);

            var service = new CustomerService(
                httpClient,
                NullLogger<CustomerService>.Instance);

            // Act
            Func<Task> act = async () => await service.GetCustomerAsync(999);

            // Assert
            await act.Should().ThrowAsync<HttpRequestException>();
        }
    }
}
