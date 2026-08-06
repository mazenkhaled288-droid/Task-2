using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Task_2.SalesDatabase.Models;

namespace Task_2.SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public SalesContext() { }

        public SalesContext(DbContextOptions<SalesContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Scaffold-DbContext 'Data Source=.\\MSSQLSERVER01;Initial Catalog= ;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;' Microsoft.EntityFrameworkCore.SqlServer");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Product Entity Constraints ---
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.ProductId);

                entity.Property(p => p.Name)
                      .HasMaxLength(50)
                      .IsUnicode(true)
                      .IsRequired();

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                // Constraint المطلوب في خطوة رقم 6: Description بحجم 250 و Default Value "No description"
                entity.Property(p => p.Description)
                      .HasMaxLength(250)
                      .HasDefaultValue("No description");
            });

            // --- Customer Entity Constraints ---
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.CustomerId);

                entity.Property(c => c.Name)
                      .HasMaxLength(100)
                      .IsUnicode(true)
                      .IsRequired();

                entity.Property(c => c.Email)
                      .HasMaxLength(80)
                      .IsUnicode(false)
                      .IsRequired();
            });

            // --- Store Entity Constraints ---
            modelBuilder.Entity<Store>(entity =>
            {
                entity.HasKey(s => s.StoreId);

                entity.Property(s => s.Name)
                      .HasMaxLength(80)
                      .IsUnicode(true)
                      .IsRequired();
            });

           
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(s => s.SaleId);

               
                entity.Property(s => s.Date)
                      .HasDefaultValueSql("GETDATE()");

                entity.HasOne(s => s.Product)
                      .WithMany(p => p.Sales)
                      .HasForeignKey(s => s.ProductId);

                entity.HasOne(s => s.Customer)
                      .WithMany(c => c.Sales)
                      .HasForeignKey(s => s.CustomerId);

                entity.HasOne(s => s.Store)
                      .WithMany(st => st.Sales)
                      .HasForeignKey(s => s.StoreId);
            });
        }
    }
}
