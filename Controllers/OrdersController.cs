using DotNetTakeHomeInterview.DTOs;
using DotNetTakeHomeInterview.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTakeHomeInterview.Controllers
{
    // TODO: Implement the API controller
    // Requirements:
    // - Use [ApiController] and [Route] attributes
    // - Inject IOrderService
    // - Implement POST endpoint for creating orders
    // - Implement GET endpoint for retrieving orders by ID
    // - Handle validation errors appropriately
    // - Return proper HTTP status codes

    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        // TODO: Add constructor and inject IOrderService

        // TODO: Implement POST endpoint
        // - Accept CreateOrderRequest in body
        // - Validate model state
        // - Call service to create order
        // - Return CreatedAtAction with order data

        // TODO: Implement GET endpoint with ID parameter
        // - Call service to get order by ID
        // - Return NotFound if order doesn't exist
        // - Return Ok with order data if found
    }
}