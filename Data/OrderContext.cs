using DotNetTakeHomeInterview.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNetTakeHomeInterview.Data
{
    // TODO: Implement the Entity Framework DbContext
    // Requirements:
    // - Inherit from DbContext
    // - Add DbSet<Order> property
    // - Configure entity mappings in OnModelCreating

    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options)
        {
        }

        // TODO: Add DbSet<Order> property

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TODO: Configure Order entity mapping
            // - Set primary key
            // - Configure ProductName as required with max length
            // - Set UnitPrice column type to decimal(18,2)
            // - Ignore TotalPrice (computed property)
        }
    }
}