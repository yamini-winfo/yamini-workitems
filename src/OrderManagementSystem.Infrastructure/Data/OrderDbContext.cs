using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Contracts.Models;

namespace OrderManagementSystem.Infrastructure.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Map entities to lowercase table names for PostgreSQL
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<OrderItem>().ToTable("orderitems");
            modelBuilder.Entity<Customer>().ToTable("customers");
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<Inventory>().ToTable("inventory");
        }
    }
}