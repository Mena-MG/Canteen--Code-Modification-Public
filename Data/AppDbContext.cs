using canteenSYS.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace canteenSYS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderMenuItem> orderMenuItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<MenuItem>()
                .HasIndex(m => m.Name)
                .IsUnique();

            
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Wallet)
                .WithOne(w => w.Customer)
                .HasForeignKey<Wallet>(w => w.CustomerId);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<OrderMenuItem>()
                .HasKey(x => new { x.OrderId, x.MenuItemId });

            modelBuilder.Entity<OrderMenuItem>()
                .HasOne(x => x.Order)
                .WithMany(o => o.OrderMenuItems)
                .HasForeignKey(x => x.OrderId);

            modelBuilder.Entity<OrderMenuItem>()
                .HasOne(x => x.MenuItem)
                .WithMany(m => m.OrderMenuItems)
                .HasForeignKey(x => x.MenuItemId);

           

            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, Name = "Burger", Price = 25, IsAvailable = true },
                new MenuItem { Id = 2, Name = "Juice", Price = 10, IsAvailable = true },
                new MenuItem { Id = 3, Name = "Pizza", Price = 30, IsAvailable = true },
                new MenuItem { Id = 4, Name = "Sandwich", Price = 15, IsAvailable = true },
                new MenuItem { Id = 5, Name = "Water", Price = 5, IsAvailable = true }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FullName = "Ahmed Ali", Role = "Student", Class = "10A", Email = "ahmed.ali@example.com" },
                new Customer { Id = 2, FullName = "Mona Youssef", Role = "Student", Class = "11B", Email = "mona.youssef@example.com" },
                new Customer { Id = 3, FullName = "Tamer Hassan", Role = "Teacher", Class = null, Email = "tamer.hassan@example.com" }
            );

            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id = 1, CustomerId = 1, Balance = 100, IsActive = true, LastTopUp = new DateTime(2026, 2, 19, 10, 0, 0) },
                new Wallet { Id = 2, CustomerId = 2, Balance = 50, IsActive = true, LastTopUp = new DateTime(2026, 2, 20, 10, 0, 0) },
                new Wallet { Id = 3, CustomerId = 3, Balance = 200, IsActive = true, LastTopUp = new DateTime(2026, 2, 21, 10, 0, 0) }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, CustomerId = 1, OrderDate = new DateTime(2026, 2, 21, 7, 0, 0), Status = "Pending", TotalAmount = 35 },
                new Order { Id = 2, CustomerId = 2, OrderDate = new DateTime(2026, 2, 21, 9, 0, 0), Status = "Ready", TotalAmount = 40 },
                new Order { Id = 3, CustomerId = 3, OrderDate = new DateTime(2026, 2, 21, 11, 0, 0), Status = "Delivered", TotalAmount = 25 }
            );

            modelBuilder.Entity<OrderMenuItem>().HasData(
                new OrderMenuItem { OrderId = 1, MenuItemId = 1, Quantity = 1 },
                new OrderMenuItem { OrderId = 1, MenuItemId = 2, Quantity = 1 },
                new OrderMenuItem { OrderId = 2, MenuItemId = 3, Quantity = 1 },
                new OrderMenuItem { OrderId = 2, MenuItemId = 4, Quantity = 2 },
                new OrderMenuItem { OrderId = 3, MenuItemId = 1, Quantity = 1 }
            );

          
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 2);
        }
    }
}