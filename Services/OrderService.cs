using DotNetTakeHomeInterview.Data;
using DotNetTakeHomeInterview.DTOs;
using DotNetTakeHomeInterview.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNetTakeHomeInterview.Services
{
    // TODO: Implement the order service
    // Requirements:
    // - Implement IOrderService interface
    // - Use OrderContext for database operations
    // - Handle creating and retrieving orders
    // - Map between entities and DTOs

    public class OrderService : IOrderService
    {
        private readonly OrderContext _context;

        public OrderService(OrderContext context)
        {
            _context = context;
        }

        // TODO: Implement CreateOrderAsync method
        // - Create Order entity from request
        // - Save to database
        // - Return OrderResponse

        // TODO: Implement GetOrderByIdAsync method
        // - Find order by ID
        // - Return OrderResponse or null if not found
    }
}