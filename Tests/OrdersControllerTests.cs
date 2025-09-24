using DotNetTakeHomeInterview.Controllers;
using DotNetTakeHomeInterview.DTOs;
using DotNetTakeHomeInterview.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DotNetTakeHomeInterview.Tests
{
    // TODO: Implement unit tests for OrdersController
    // Test scenarios to cover:
    // - CreateOrder with valid request returns CreatedAtAction
    // - CreateOrder with invalid model state returns BadRequest
    // - GetOrder with existing order returns Ok with order data
    // - GetOrder with non-existing order returns NotFound

    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _mockOrderService = new Mock<IOrderService>();
            _controller = new OrdersController(_mockOrderService.Object);
        }

        [Fact]
        public async Task CreateOrder_ValidRequest_ReturnsCreatedResult()
        {
            // TODO: Implement test
            // Arrange: Create request and mock service response
            // Act: Call CreateOrder
            // Assert: Verify CreatedAtActionResult is returned
        }

        [Fact]
        public async Task GetOrder_ExistingOrder_ReturnsOkResult()
        {
            // TODO: Implement test
            // Arrange: Mock service to return order
            // Act: Call GetOrder
            // Assert: Verify OkObjectResult is returned
        }

        [Fact]
        public async Task GetOrder_NonExistingOrder_ReturnsNotFound()
        {
            // TODO: Implement test
            // Arrange: Mock service to return null
            // Act: Call GetOrder
            // Assert: Verify NotFoundResult is returned
        }
    }
}