using Microsoft.EntityFrameworkCore;
using StockManagement.Shared.Models;

namespace StockManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics", Description = "Electronic items and gadgets" },
            new Category { Id = 2, Name = "Clothing", Description = "Apparel and accessories" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", SKU = "ELEC-LAP-001", CategoryId = 1, Price = 999.99m, Quantity = 5 },
            new Product { Id = 2, Name = "Smartphone", SKU = "ELEC-PHO-002", CategoryId = 1, Price = 499.99m, Quantity = 15 },
            new Product { Id = 3, Name = "T-Shirt", SKU = "CLO-TSH-001", CategoryId = 2, Price = 19.99m, Quantity = 50 },
            new Product { Id = 4, Name = "Jeans", SKU = "CLO-JEA-002", CategoryId = 2, Price = 39.99m, Quantity = 8 }
        );
    }
}
