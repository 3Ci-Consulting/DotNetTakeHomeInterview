using DotNetTakeHomeInterview.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace DotNetTakeHomeInterview.Tests
{
    // TODO: Implement integration tests
    // Test scenarios to cover:
    // - Full create and get order flow works end-to-end
    // - Invalid order data returns BadRequest
    // - Getting non-existing order returns NotFound

    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task CreateAndGetOrder_FullFlow_Success()
        {
            // TODO: Implement integration test
            // 1. Create an order via POST /api/orders
            // 2. Verify the response is Created with correct data
            // 3. Get the order via GET /api/orders/{id}
            // 4. Verify the retrieved order matches the created one
        }

        [Fact]
        public async Task CreateOrder_InvalidData_ReturnsBadRequest()
        {
            // TODO: Implement test for validation
            // Send invalid order data and verify BadRequest response
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNotFound()
        {
            // TODO: Implement test
            // Try to get non-existing order and verify NotFound response
        }
    }
}