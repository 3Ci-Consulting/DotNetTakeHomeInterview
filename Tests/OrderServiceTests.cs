using DotNetTakeHomeInterview.Data;
using DotNetTakeHomeInterview.DTOs;
using DotNetTakeHomeInterview.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace DotNetTakeHomeInterview.Tests
{
    // TODO: Implement unit tests for OrderService
    // Test scenarios to cover:
    // - CreateOrderAsync with valid request returns correct response
    // - GetOrderByIdAsync with existing order returns correct response  
    // - GetOrderByIdAsync with non-existing order returns null
    // - Verify TotalPrice calculation is correct

    public class OrderServiceTests : IDisposable
    {

        private readonly OrderContext _context;
        private readonly Mock<IOrderService> _mockOrderService;

        public OrderServiceTests()
        {
            // Setup in-memory database for testing
            var options = new DbContextOptionsBuilder<OrderContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new OrderContext(options);
            _mockOrderService = new Mock<IOrderService>();
        }

        [Fact]
        public async Task CreateOrderAsync_ValidRequest_ReturnsOrderResponse()
        {
            // TODO: Implement test
            // Arrange: Create a valid CreateOrderRequest
            // Act: Call CreateOrderAsync
            // Assert: Verify the returned OrderResponse is correct
        }

        [Fact]
        public async Task GetOrderByIdAsync_ExistingOrder_ReturnsOrderResponse()
        {
            // TODO: Implement test
            // Arrange: Create an order first
            // Act: Call GetOrderByIdAsync with the order ID
            // Assert: Verify the returned OrderResponse matches
        }

        [Fact]
        public async Task GetOrderByIdAsync_NonExistingOrder_ReturnsNull()
        {
            // TODO: Implement test
            // Act: Call GetOrderByIdAsync with non-existing ID
            // Assert: Verify null is returned
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}