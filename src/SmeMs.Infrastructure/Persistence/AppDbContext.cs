

using Microsoft.EntityFrameworkCore;
using SmeMs.Domain.Entities;

namespace SmeMs.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { 
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();

    }
}
