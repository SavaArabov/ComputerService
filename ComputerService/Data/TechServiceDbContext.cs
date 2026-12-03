using ComputerService.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerService.Data
{
    public class TechServiceDbContext : DbContext
    {

        public TechServiceDbContext()
        {
            
        }
        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options)
        {
            
        }


        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<RepairOrder> RepairOrders { get; set; }
        public DbSet<RepairTask> RepairTasks { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(optionsBuilder.IsConfigured == false)
            {
                optionsBuilder.UseSqlServer("Server=localhost,1433;Database=TechServiceDb;User Id=sa;Password=Strong!Password123;Encrypt=True;TrustServerCertificate=True;");
            }
                
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Devices)
                .WithOne(d => d.Customer)
                .HasForeignKey(d => d.CustomerId);


            modelBuilder.Entity<Device>()
                .HasMany(d => d.RepairOrders)
                .WithOne(ro => ro.Device)
                .HasForeignKey(ro => ro.DeviceId);


            modelBuilder.Entity<RepairOrder>()
                .HasMany(ro => ro.RepairTasks)
                .WithOne(rt => rt.RepairOrder)
                .HasForeignKey(rt => rt.RepairOrderId);


            base.OnModelCreating(modelBuilder);
        }

    
    }
}
